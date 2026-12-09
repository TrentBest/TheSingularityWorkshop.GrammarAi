using System.Text;

namespace TheSingularityWorkshop.GrammarAi;

/// <summary>
/// Immutable, self-describing grammar that connects protocol symbols through integer-backed production rules.
/// </summary>
/// <remarks>
/// Grammar construction validates the grammar's internal structure, but does not load external protocol
/// definitions. Protocol-terminal references are identity links only; the consumer must resolve them
/// against the corresponding protocol definition before treating a grammar as fully linked.
/// </remarks>
public sealed class GrammarDefinition
{
    private readonly IReadOnlyList<GrammarRule> _rules;
    private readonly HashSet<ulong> _nonTerminals;

    internal GrammarDefinition(ulong id, string name, ulong startSymbol, IEnumerable<GrammarRule> rules)
    {
        if (id == 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A grammar name is required.", nameof(name));
        if (name.Length > GrammarLimits.MaxNameCharacters) throw new ArgumentException($"A grammar name cannot exceed {GrammarLimits.MaxNameCharacters} characters.", nameof(name));
        if (startSymbol == 0) throw new ArgumentOutOfRangeException(nameof(startSymbol));

        ArgumentNullException.ThrowIfNull(rules);
        var values = rules.Take(GrammarLimits.MaxRules + 1).ToArray();
        if (values.Length > GrammarLimits.MaxRules)
            throw new ArgumentException($"A grammar cannot contain more than {GrammarLimits.MaxRules} rules.", nameof(rules));
        if (values.Any(rule => rule is null))
            throw new ArgumentException("A grammar cannot contain null rules.", nameof(rules));
        var totalSymbols = values.Sum(rule => (long)rule.RightHandSide.Count);
        if (totalSymbols > GrammarLimits.MaxTotalSymbols)
            throw new ArgumentException($"A grammar cannot contain more than {GrammarLimits.MaxTotalSymbols} production symbols in total.", nameof(rules));
        if (values.GroupBy(x => x.Id).Any(g => g.Count() > 1))
            throw new ArgumentException("A grammar cannot define the same rule ID more than once.", nameof(rules));

        _nonTerminals = values.Select(x => x.LeftHandSide).ToHashSet();
        if (!_nonTerminals.Contains(startSymbol))
            throw new ArgumentException("The start symbol must be the left-hand side of a grammar rule.", nameof(startSymbol));

        foreach (var symbol in values.SelectMany(x => x.RightHandSide).Where(x => x.IsNonTerminal))
        {
            if (!_nonTerminals.Contains(symbol.Id))
                throw new ArgumentException($"Grammar nonterminal '{symbol.Id}' has no production rule.", nameof(rules));
        }

        Id = id;
        Name = name;
        StartSymbol = startSymbol;
        _rules = Array.AsReadOnly(values);
    }

    /// <summary>Gets the grammar's nonzero identity.</summary>
    public ulong Id { get; }

    /// <summary>Gets the grammar's human-readable name.</summary>
    public string Name { get; }

    /// <summary>Gets the nonzero identity of the start nonterminal.</summary>
    public ulong StartSymbol { get; }

    /// <summary>Gets the immutable ordered production rules in declaration order.</summary>
    public IReadOnlyList<GrammarRule> Rules => _rules;

    /// <summary>
    /// Finds distinct protocol-terminal references the host's resolver cannot resolve.
    /// </summary>
    /// <param name="isResolved">
    /// Host-supplied lookup that returns true when a protocol and symbol identity are known.
    /// </param>
    /// <returns>Unresolved references in first-use order, without duplicates.</returns>
    /// <remarks>
    /// GrammarAi does not load protocol definitions or depend on ProtocolAi. The host supplies
    /// the lookup so it can use its own registry or protocol implementation. This checks identity
    /// existence only; it does not establish semantic compatibility between grammar and protocol versions.
    /// </remarks>
    /// <exception cref="ArgumentNullException"><paramref name="isResolved"/> is null.</exception>
    public IReadOnlyList<GrammarProtocolReference> FindUnresolvedProtocolReferences(
        Func<GrammarProtocolReference, bool> isResolved)
    {
        ArgumentNullException.ThrowIfNull(isResolved);

        var unresolved = new List<GrammarProtocolReference>();
        var seen = new HashSet<GrammarProtocolReference>();

        foreach (var symbol in _rules.SelectMany(rule => rule.RightHandSide))
        {
            if (symbol.ProtocolReference is not { } reference || !seen.Add(reference))
                continue;

            if (!isResolved(reference))
                unresolved.Add(reference);
        }

        return unresolved.AsReadOnly();
    }

    /// <summary>
    /// Finds nonterminals that cannot be reached by following productions from the start symbol.
    /// </summary>
    /// <remarks>
    /// Unreachable nonterminals are reported as analysis findings, not construction errors. A grammar may
    /// intentionally retain reusable or host-selected fragments that are not reachable from its current start symbol.
    /// Results follow the first declaration order of each nonterminal and do not mutate the grammar.
    /// </remarks>
    /// <returns>An immutable list of unreachable nonterminal identities in declaration order.</returns>
    public IReadOnlyList<ulong> FindUnreachableNonTerminals()
    {
        var productions = new Dictionary<ulong, List<ulong>>();
        foreach (var rule in _rules)
        {
            if (!productions.TryGetValue(rule.LeftHandSide, out var references))
            {
                references = [];
                productions.Add(rule.LeftHandSide, references);
            }

            foreach (var symbol in rule.RightHandSide)
            {
                if (symbol.IsNonTerminal)
                    references.Add(symbol.Id);
            }
        }

        var reachable = new HashSet<ulong> { StartSymbol };
        var pending = new Queue<ulong>();
        pending.Enqueue(StartSymbol);

        while (pending.Count > 0)
        {
            var current = pending.Dequeue();
            if (!productions.TryGetValue(current, out var references))
                continue;

            foreach (var reference in references)
            {
                if (reachable.Add(reference))
                    pending.Enqueue(reference);
            }
        }

        var reported = new HashSet<ulong>();
        var unreachable = new List<ulong>();
        foreach (var rule in _rules)
        {
            if (!reachable.Contains(rule.LeftHandSide) && reported.Add(rule.LeftHandSide))
                unreachable.Add(rule.LeftHandSide);
        }

        return Array.AsReadOnly(unreachable.ToArray());
    }

    /// <summary>
    /// Finds nonterminals that cannot derive a finite sequence of terminal symbols.
    /// </summary>
    /// <remarks>
    /// A nonterminal is generating when at least one of its productions contains only terminals
    /// and already-generating nonterminals. Empty (epsilon) productions are generating. This
    /// cycle-safe worklist analysis handles direct and mutual recursion without parsing input or
    /// deciding whether external protocol references exist. Each production-symbol occurrence is
    /// processed a bounded number of times, giving linear time in the declared grammar size.
    /// Results follow first declaration order and do not mutate the grammar.
    /// </remarks>
    /// <returns>An immutable list of non-generating nonterminal identities in declaration order.</returns>
    public IReadOnlyList<ulong> FindNonGeneratingNonTerminals()
    {
        // Track reverse dependencies so each production symbol is processed once.
        // This keeps the fixed-point analysis linear in the declared grammar size.
        var remainingDependencies = new int[_rules.Count];
        var dependentRules = new Dictionary<ulong, List<int>>();
        var readyRules = new Queue<int>();

        for (var ruleIndex = 0; ruleIndex < _rules.Count; ruleIndex++)
        {
            var rule = _rules[ruleIndex];
            foreach (var symbol in rule.RightHandSide)
            {
                if (symbol.IsProtocolSymbol)
                    continue;

                remainingDependencies[ruleIndex]++;
                if (!dependentRules.TryGetValue(symbol.Id, out var dependents))
                {
                    dependents = [];
                    dependentRules.Add(symbol.Id, dependents);
                }

                dependents.Add(ruleIndex);
            }

            // Epsilon and terminal-only productions can generate immediately.
            if (remainingDependencies[ruleIndex] == 0)
                readyRules.Enqueue(ruleIndex);
        }

        var generating = new HashSet<ulong>();
        while (readyRules.Count > 0)
        {
            var rule = _rules[readyRules.Dequeue()];
            if (!generating.Add(rule.LeftHandSide))
                continue;

            if (!dependentRules.TryGetValue(rule.LeftHandSide, out var dependents))
                continue;

            foreach (var dependentRuleIndex in dependents)
            {
                remainingDependencies[dependentRuleIndex]--;
                if (remainingDependencies[dependentRuleIndex] == 0)
                    readyRules.Enqueue(dependentRuleIndex);
            }
        }

        var reported = new HashSet<ulong>();
        var nonGenerating = new List<ulong>();
        foreach (var rule in _rules)
        {
            if (!generating.Contains(rule.LeftHandSide) && reported.Add(rule.LeftHandSide))
                nonGenerating.Add(rule.LeftHandSide);
        }

        return Array.AsReadOnly(nonGenerating.ToArray());
    }

    /// <summary>
    /// Emits a deterministic representation suitable for inclusion in an AI-facing protocol description.
    /// </summary>
    /// <returns>A stable text representation of this grammar.</returns>
    public string Describe()
    {
        var builder = new StringBuilder();
        builder.Append('[').Append(Id).Append("] ").Append(Name)
            .Append(" start=[").Append(StartSymbol).Append(']');

        foreach (var rule in _rules)
        {
            builder.Append('\n');
            builder.Append("  rule [").Append(rule.Id).Append("] [")
                .Append(rule.LeftHandSide).Append("] -> ");

            if (rule.RightHandSide.Count == 0)
            {
                builder.Append('ε');
                continue;
            }

            for (var i = 0; i < rule.RightHandSide.Count; i++)
            {
                if (i > 0) builder.Append(' ');
                var symbol = rule.RightHandSide[i];
                if (symbol.IsProtocolSymbol)
                {
                    var reference = symbol.ProtocolReference!.Value;
                    builder.Append('[').Append(reference.ProtocolId).Append(':').Append(reference.SymbolId).Append(']');
                }
                else
                {
                    builder.Append('<').Append(symbol.Id).Append('>');
                }
            }
        }

        return builder.ToString();
    }

    /// <summary>Returns the deterministic representation produced by <see cref="Describe"/>.</summary>
    /// <returns>The grammar description.</returns>
    public override string ToString() => Describe();
}
