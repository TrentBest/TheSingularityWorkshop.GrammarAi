namespace TheSingularityWorkshop.GrammarAi;

/// <summary>ABNF rule-definition operator.</summary>
public enum AbnfRuleOperator : byte
{
    /// <summary>Defines the initial rule body using ABNF '='.</summary>
    Define = 0,
    /// <summary>Adds an incremental rule contribution using ABNF '=/' after an initial definition.</summary>
    IncrementalDefine = 1
}
/// <summary>Case behavior for an ABNF character value.</summary>
public enum AbnfCharacterCase : byte
{
    /// <summary>ASCII letters in the quoted string match without regard to case.</summary>
    Insensitive = 0,
    /// <summary>ASCII letters in the quoted string match with case preserved.</summary>
    Sensitive = 1
}
/// <summary>Radix used by an ABNF numeric value.</summary>
public enum AbnfNumericBase : byte
{
    /// <summary>Binary numeric notation (base 2).</summary>
    Binary = 2,
    /// <summary>Decimal numeric notation (base 10).</summary>
    Decimal = 10,
    /// <summary>Hexadecimal numeric notation (base 16).</summary>
    Hexadecimal = 16
}
/// <summary>Shape of an ABNF numeric value.</summary>
public enum AbnfNumericForm : byte
{
    /// <summary>One numeric octet.</summary>
    Single = 0,
    /// <summary>A nonempty sequence of numeric octets.</summary>
    Sequence = 1,
    /// <summary>An inclusive range represented by two ordered endpoints.</summary>
    Range = 2
}
/// <summary>ABNF standards profile supported by this representation.</summary>
public enum AbnfProfile : byte
{
    /// <summary>ABNF structural conventions from RFC 5234 with case-sensitive string support from RFC 7405.</summary>
    Rfc5234Rfc7405 = 0
}
/// <summary>Stable kinds of structural ABNF validation findings.</summary>
public enum AbnfValidationCode : byte
{
    /// <summary>A rule name does not satisfy the supported ASCII ABNF rule-name form.</summary>
    InvalidRuleName,
    /// <summary>A rule has more than one initial definition.</summary>
    DuplicateInitialDefinition,
    /// <summary>An incremental definition appears before the rule's initial definition.</summary>
    IncrementalDefinitionWithoutBase,
    /// <summary>A reference names no declared rule.</summary>
    UnresolvedRuleReference,
    /// <summary>The definition exceeds a configured structural resource limit.</summary>
    ResourceLimitExceeded
}

/// <summary>A structural validation finding. It does not evaluate ABNF language membership.</summary>
/// <param name="Code">Stable category of the structural finding.</param>
/// <param name="Message">Human-readable explanation of the finding.</param>
/// <param name="RuleName">Rule associated with the finding, when one is available.</param>
public sealed record AbnfValidationIssue(AbnfValidationCode Code, string Message, string? RuleName = null);

/// <summary>Finite resource limits for an ABNF definition.</summary>
public static class AbnfLimits
{
    /// <summary>Maximum number of source-ordered rule definitions in one grammar.</summary>
    public const int MaxRules = 4096;
    /// <summary>Maximum supported length of an ABNF rule name.</summary>
    public const int MaxRuleNameCharacters = 64;
    /// <summary>Maximum character count in a quoted character value.</summary>
    public const int MaxCharacterValueCharacters = 4096;
    /// <summary>Maximum character count in an opaque prose value.</summary>
    public const int MaxProseValueCharacters = 4096;
    /// <summary>Maximum aggregate expression-node visits during validation.</summary>
    public const int MaxExpressionNodes = 65536;
    /// <summary>Maximum expression nesting depth accepted by validation.</summary>
    public const int MaxExpressionDepth = 128;
    /// <summary>Maximum number of elements in one alternation or concatenation.</summary>
    public const int MaxElementsPerExpression = 1024;
    /// <summary>Maximum finite lower or upper repetition bound.</summary>
    public const uint MaxFiniteRepetition = 1_000_000;
    /// <summary>Maximum number of octet components in a numeric value.</summary>
    public const int MaxNumericComponents = 4096;
}

/// <summary>Base type for immutable ABNF expressions.</summary>
public abstract class AbnfExpression { }

/// <summary>ABNF alternation (language union, not prioritized choice).</summary>
public sealed class AbnfAlternation : AbnfExpression
{
    /// <summary>Creates an alternation containing at least two immutable alternatives.</summary>
    /// <param name="choices">Alternative expressions; copied and bounded by <see cref="AbnfLimits.MaxElementsPerExpression"/>.</param>
    public AbnfAlternation(IEnumerable<AbnfExpression> choices) => Choices = AbnfCollections.Copy(choices, nameof(choices), 2);
    /// <summary>Gets alternatives in their supplied order.</summary>
    public IReadOnlyList<AbnfExpression> Choices { get; }
}
/// <summary>Ordered ABNF concatenation.</summary>
public sealed class AbnfConcatenation : AbnfExpression
{
    /// <summary>Creates a concatenation containing at least one expression.</summary>
    /// <param name="elements">Expressions in required source order; copied into a read-only snapshot.</param>
    public AbnfConcatenation(IEnumerable<AbnfExpression> elements) => Elements = AbnfCollections.Copy(elements, nameof(elements), 1);
    /// <summary>Gets concatenated expressions in source order.</summary>
    public IReadOnlyList<AbnfExpression> Elements { get; }
}
/// <summary>ABNF repetition. A null maximum means unbounded language repetition, not unbounded evaluation.</summary>
public sealed class AbnfRepetition : AbnfExpression
{
    /// <summary>Creates a bounded or unbounded repetition expression.</summary>
    /// <param name="minimum">Minimum number of repetitions.</param>
    /// <param name="maximum">Maximum number of repetitions, or <see langword="null"/> for unbounded language repetition.</param>
    /// <param name="element">Expression repeated by this node.</param>
    /// <exception cref="ArgumentOutOfRangeException">A finite bound is reversed or exceeds <see cref="AbnfLimits.MaxFiniteRepetition"/>.</exception>
    public AbnfRepetition(uint minimum, uint? maximum, AbnfExpression element)
    {
        if (maximum is { } max && (minimum > max || max > AbnfLimits.MaxFiniteRepetition))
            throw new ArgumentOutOfRangeException(nameof(maximum), "Finite repetition bounds must be ordered and within the configured limit.");
        if (minimum > AbnfLimits.MaxFiniteRepetition)
            throw new ArgumentOutOfRangeException(nameof(minimum));
        Element = element ?? throw new ArgumentNullException(nameof(element));
        Minimum = minimum; Maximum = maximum;
    }
    /// <summary>Gets the minimum repetition count.</summary>
    public uint Minimum { get; }
    /// <summary>Gets the finite maximum, or <see langword="null"/> when the language repetition is unbounded.</summary>
    public uint? Maximum { get; }
    /// <summary>Gets the repeated expression.</summary>
    public AbnfExpression Element { get; }
}
/// <summary>Reference to an ABNF rule name; linking is case-insensitive.</summary>
public sealed class AbnfRuleReference : AbnfExpression
{
    /// <summary>Creates a reference to a syntactically valid ABNF rule name.</summary>
    /// <param name="name">Rule name; references are linked case-insensitively.</param>
    public AbnfRuleReference(string name) { AbnfNames.RequireValid(name, nameof(name)); Name = name; }
    /// <summary>Gets the referenced rule name, preserving its supplied spelling.</summary>
    public string Name { get; }
}
/// <summary>ASCII character string with explicit RFC 5234/RFC 7405 case behavior.</summary>
public sealed class AbnfCharacterValue : AbnfExpression
{
    /// <summary>Creates an ASCII quoted-string value with explicit matching case behavior.</summary>
    /// <param name="value">Quoted-string contents without delimiters.</param>
    /// <param name="caseMode">Whether ASCII letters are matched case-sensitively.</param>
    /// <exception cref="ArgumentException">The value contains characters outside the supported RFC quoted-string range.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The value is too long or the case mode is undefined.</exception>
    public AbnfCharacterValue(string value, AbnfCharacterCase caseMode)
    {
        ArgumentNullException.ThrowIfNull(value);
        if (value.Length > AbnfLimits.MaxCharacterValueCharacters) throw new ArgumentOutOfRangeException(nameof(value));
        if (value.Any(c => c < 0x20 || c == '"' || c > 0x7e)) throw new ArgumentException("ABNF character values must use the RFC quoted-string ASCII range; Unicode/UTF-8 conversion is not implicit.", nameof(value));
        if (!Enum.IsDefined(caseMode)) throw new ArgumentOutOfRangeException(nameof(caseMode));
        Value = value; CaseMode = caseMode;
    }
    /// <summary>Gets the quoted-string contents without delimiters.</summary>
    public string Value { get; }
    /// <summary>Gets the explicit character matching case mode.</summary>
    public AbnfCharacterCase CaseMode { get; }
}
/// <summary>Numeric octet value. Range form has two inclusive endpoints; sequence form is nonempty.</summary>
public sealed class AbnfNumericValue : AbnfExpression
{
    /// <summary>Creates a numeric octet value in the selected radix and structural form.</summary>
    /// <param name="numberBase">ABNF numeric radix.</param>
    /// <param name="form">Single-octet, sequence, or inclusive-range shape.</param>
    /// <param name="values">Octet components; copied into a read-only snapshot.</param>
    /// <exception cref="ArgumentException">The component count does not match the selected form or range endpoints are reversed.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The radix, form, or component count is outside the supported limits.</exception>
    public AbnfNumericValue(AbnfNumericBase numberBase, AbnfNumericForm form, IEnumerable<byte> values)
    {
        if (!Enum.IsDefined(numberBase)) throw new ArgumentOutOfRangeException(nameof(numberBase));
        if (!Enum.IsDefined(form)) throw new ArgumentOutOfRangeException(nameof(form));
        var copy = AbnfCollections.Copy(values, nameof(values), 1, AbnfLimits.MaxNumericComponents);
        if (copy.Count > AbnfLimits.MaxNumericComponents) throw new ArgumentOutOfRangeException(nameof(values));
        if (form == AbnfNumericForm.Single && copy.Count != 1) throw new ArgumentException("A single numeric value contains exactly one octet.", nameof(values));
        if (form == AbnfNumericForm.Range && (copy.Count != 2 || copy[0] > copy[1])) throw new ArgumentException("A numeric range contains exactly two ordered inclusive endpoints.", nameof(values));
        Form = form; Base = numberBase; Values = copy;
    }
    /// <summary>Gets the numeric notation radix.</summary>
    public AbnfNumericBase Base { get; }
    /// <summary>Gets the structural form of the numeric value.</summary>
    public AbnfNumericForm Form { get; }
    /// <summary>Gets the octet components; range form contains inclusive lower and upper endpoints.</summary>
    public IReadOnlyList<byte> Values { get; }
}
/// <summary>Opaque ABNF prose value. It is descriptive and is never treated as an executable recognizer.</summary>
public sealed class AbnfProseValue : AbnfExpression
{
    /// <summary>Creates an opaque, descriptive ABNF prose value.</summary>
    /// <param name="description">Prose contents without the ABNF delimiters.</param>
    /// <remarks>The value is retained as documentation and is not interpreted as a recognizer.</remarks>
    public AbnfProseValue(string description)
    {
        ArgumentNullException.ThrowIfNull(description);
        if (description.Length > AbnfLimits.MaxProseValueCharacters) throw new ArgumentOutOfRangeException(nameof(description));
        if (description.Any(c => c < 0x20 || c > 0x7e || c == '>'))
            throw new ArgumentException("ABNF prose values must use the RFC prose-value ASCII range and cannot contain the closing delimiter.", nameof(description));
        Description = description;
    }
    /// <summary>Gets the uninterpreted prose description.</summary>
    public string Description { get; }
}
/// <summary>Explicit grouping retained for source fidelity and diagnostics.</summary>
public sealed class AbnfGroup : AbnfExpression
{
    /// <summary>Creates an explicit grouping node around an expression.</summary>
    /// <param name="expression">Grouped expression.</param>
    public AbnfGroup(AbnfExpression expression) => Expression = expression ?? throw new ArgumentNullException(nameof(expression));
    /// <summary>Gets the grouped expression.</summary>
    public AbnfExpression Expression { get; }
}
/// <summary>Explicit optional expression, equivalent in recognition to repetition 0..1.</summary>
public sealed class AbnfOption : AbnfExpression
{
    /// <summary>Creates an optional expression node (zero or one occurrence).</summary>
    /// <param name="expression">Optional expression.</param>
    public AbnfOption(AbnfExpression expression) => Expression = expression ?? throw new ArgumentNullException(nameof(expression));
    /// <summary>Gets the optional expression.</summary>
    public AbnfExpression Expression { get; }
}
/// <summary>One source-ordered definition or incremental contribution to an ABNF rule.</summary>
public sealed class AbnfRuleDefinition
{
    /// <summary>Creates one initial or incremental rule definition.</summary>
    /// <param name="name">ASCII ABNF rule name.</param>
    /// <param name="operator">Initial definition or incremental contribution operator.</param>
    /// <param name="expression">Rule expression.</param>
    public AbnfRuleDefinition(string name, AbnfRuleOperator @operator, AbnfExpression expression)
    {
        AbnfNames.RequireValid(name, nameof(name));
        if (!Enum.IsDefined(@operator)) throw new ArgumentOutOfRangeException(nameof(@operator));
        Name = name; Operator = @operator; Expression = expression ?? throw new ArgumentNullException(nameof(expression));
    }
    /// <summary>Gets the rule name, preserving its supplied spelling.</summary>
    public string Name { get; }
    /// <summary>Gets whether this is an initial or incremental rule definition.</summary>
    public AbnfRuleOperator Operator { get; }
    /// <summary>Gets the expression contributed by this definition.</summary>
    public AbnfExpression Expression { get; }
}

/// <summary>An immutable ABNF definition pinned to RFC 5234 plus RFC 7405 structural semantics.</summary>
/// <remarks>This model validates structure and rule links only. It does not import source, parse input, or recognize strings.</remarks>
public sealed class AbnfGrammarDefinition
{
    private readonly IReadOnlyList<AbnfRuleDefinition> _definitions;
    /// <summary>Creates an immutable grammar from source-ordered rule definitions.</summary>
    /// <param name="definitions">Initial definitions and incremental contributions, copied into a read-only snapshot.</param>
    /// <param name="profile">Supported ABNF standards profile.</param>
    /// <exception cref="ArgumentException">No definitions are supplied or the collection contains a null item.</exception>
    /// <exception cref="ArgumentOutOfRangeException">The definition count exceeds <see cref="AbnfLimits.MaxRules"/> or the profile is undefined.</exception>
    public AbnfGrammarDefinition(IEnumerable<AbnfRuleDefinition> definitions, AbnfProfile profile = AbnfProfile.Rfc5234Rfc7405)
    {
        if (!Enum.IsDefined(profile)) throw new ArgumentOutOfRangeException(nameof(profile));
        _definitions = AbnfCollections.Copy(definitions, nameof(definitions), 1, AbnfLimits.MaxRules);
        if (_definitions.Count > AbnfLimits.MaxRules) throw new ArgumentOutOfRangeException(nameof(definitions));
        Profile = profile;
    }
    /// <summary>Gets the standards profile associated with this representation.</summary>
    public AbnfProfile Profile { get; }
    /// <summary>Gets source-ordered initial and incremental rule definitions.</summary>
    public IReadOnlyList<AbnfRuleDefinition> Definitions => _definitions;

    /// <summary>Validates names, source-order rule assembly, references, and finite structural budgets.</summary>
    public IReadOnlyList<AbnfValidationIssue> Validate()
    {
        var issues = new List<AbnfValidationIssue>();
        var declared = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var initialSeen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        long nodeCount = 0;
        foreach (var definition in _definitions)
        {
            if (!AbnfNames.IsValid(definition.Name))
                issues.Add(new(AbnfValidationCode.InvalidRuleName, $"Invalid ABNF rule name '{definition.Name}'.", definition.Name));
            if (definition.Operator == AbnfRuleOperator.Define)
            {
                if (!initialSeen.Add(definition.Name))
                    issues.Add(new(AbnfValidationCode.DuplicateInitialDefinition, $"Rule '{definition.Name}' has more than one initial '=' definition.", definition.Name));
                declared.Add(definition.Name);
            }
            else if (!declared.Contains(definition.Name))
                issues.Add(new(AbnfValidationCode.IncrementalDefinitionWithoutBase, $"Rule '{definition.Name}' uses '=/’ before an initial '=' definition.", definition.Name));

        }

        foreach (var definition in _definitions)
            Walk(definition.Expression, definition.Name, 1, ref nodeCount, issues, declared);

        return Array.AsReadOnly(issues.ToArray());
    }

    private static void Walk(AbnfExpression expression, string ruleName, int depth, ref long count,
        List<AbnfValidationIssue> issues, HashSet<string>? declared)
    {
        count++;
        if (count > AbnfLimits.MaxExpressionNodes || depth > AbnfLimits.MaxExpressionDepth)
        {
            if (!issues.Any(x => x.Code == AbnfValidationCode.ResourceLimitExceeded))
                issues.Add(new(AbnfValidationCode.ResourceLimitExceeded, "ABNF expression node or nesting-depth limit exceeded.", ruleName));
            return;
        }
        if (expression is AbnfRuleReference reference && declared is not null && !declared.Contains(reference.Name))
            issues.Add(new(AbnfValidationCode.UnresolvedRuleReference, $"Rule reference '{reference.Name}' is unresolved.", ruleName));

        IEnumerable<AbnfExpression> children = expression switch
        {
            AbnfAlternation a => a.Choices,
            AbnfConcatenation c => c.Elements,
            AbnfRepetition r => [r.Element],
            AbnfGroup g => [g.Expression],
            AbnfOption o => [o.Expression],
            _ => []
        };
        foreach (var child in children) Walk(child, ruleName, depth + 1, ref count, issues, declared);
    }
}

internal static class AbnfNames
{
    public static void RequireValid(string name, string parameter)
    {
        ArgumentNullException.ThrowIfNull(name);
        if (!IsValid(name)) throw new ArgumentException("An ABNF rule name must start with an ASCII letter and contain only ASCII letters, digits, or hyphens.", parameter);
    }
    public static bool IsValid(string name) =>
        name.Length is > 0 and <= AbnfLimits.MaxRuleNameCharacters &&
        IsLetter(name[0]) &&
        name.All(c => IsLetter(c) || c is >= '0' and <= '9' || c == '-');
    private static bool IsLetter(char c) => c is >= 'A' and <= 'Z' or >= 'a' and <= 'z';
}

internal static class AbnfCollections
{
    public static IReadOnlyList<T> Copy<T>(IEnumerable<T> values, string parameter, int minimum, int maximum = AbnfLimits.MaxElementsPerExpression)
    {
        ArgumentNullException.ThrowIfNull(values);
        var list = new List<T>(Math.Min(maximum, 16));
        foreach (var value in values)
        {
            if (value is null) throw new ArgumentException("Collections cannot contain null values.", parameter);
            if (list.Count == maximum) throw new ArgumentOutOfRangeException(parameter);
            list.Add(value);
        }
        if (list.Count < minimum) throw new ArgumentException($"At least {minimum} item(s) are required.", parameter);
        return Array.AsReadOnly(list.ToArray());
    }
}
