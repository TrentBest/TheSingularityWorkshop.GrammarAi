namespace TheSingularityWorkshop.GrammarAi;

/// <summary>
/// Stable, renderer-neutral teaching content for the Language Foundry visitor experience.
/// </summary>
/// <remarks>
/// These exhibits describe GrammarAi-owned concepts and reference GrammarAi-owned structural
/// contracts. They contain no geometry, camera, renderer, browser, input, authorization, or
/// execution payload. Hosts may project them into their own scene and presentation contracts.
/// Exhibit IDs are local content identities, not StoryBuilder destination or scene identities.
/// </remarks>
public sealed class LanguageFoundryExhibit
{
    internal LanguageFoundryExhibit(
        string id,
        string title,
        string purpose,
        IEnumerable<string> teachingPoints,
        IEnumerable<string> sourceContracts,
        GrammarStructureDefinition? structureDefinition = null,
        IEnumerable<LanguageFoundryGrammarResource>? grammarResources = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(purpose);
        ArgumentNullException.ThrowIfNull(teachingPoints);
        ArgumentNullException.ThrowIfNull(sourceContracts);

        var points = teachingPoints.ToArray();
        var contracts = sourceContracts.ToArray();
        if (points.Length == 0 || points.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("An exhibit requires non-empty teaching points.", nameof(teachingPoints));
        if (contracts.Length == 0 || contracts.Any(string.IsNullOrWhiteSpace))
            throw new ArgumentException("An exhibit requires source contract references.", nameof(sourceContracts));

        Id = id;
        Title = title;
        Purpose = purpose;
        TeachingPoints = Array.AsReadOnly(points);
        SourceContracts = Array.AsReadOnly(contracts);
        StructureDefinition = structureDefinition;
        GrammarResources = Array.AsReadOnly((grammarResources ?? []).ToArray());
    }

    /// <summary>Gets the stable local identity of this teaching exhibit.</summary>
    public string Id { get; }

    /// <summary>Gets the visitor-facing exhibit title.</summary>
    public string Title { get; }

    /// <summary>Gets the concise purpose statement for the exhibit.</summary>
    public string Purpose { get; }

    /// <summary>Gets the ordered teaching points presented by the exhibit.</summary>
    public IReadOnlyList<string> TeachingPoints { get; }

    /// <summary>Gets the GrammarAi source contracts that ground the exhibit.</summary>
    public IReadOnlyList<string> SourceContracts { get; }

    /// <summary>Gets the typed structure schema demonstrated by this exhibit, when applicable.</summary>
    public GrammarStructureDefinition? StructureDefinition { get; }

    /// <summary>Gets the bounded language resources described by this exhibit.</summary>
    public IReadOnlyList<LanguageFoundryGrammarResource> GrammarResources { get; }
}

/// <summary>One bounded grammar resource presented by the Language Foundry.</summary>
public sealed record LanguageFoundryGrammarResource
{
    internal LanguageFoundryGrammarResource(string id, string title, string scope, string sourceContract)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentException.ThrowIfNullOrWhiteSpace(scope);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceContract);
        Id = id;
        Title = title;
        Scope = scope;
        SourceContract = sourceContract;
    }

    /// <summary>Gets the stable local resource identity.</summary>
    public string Id { get; }

    /// <summary>Gets the visitor-facing resource title.</summary>
    public string Title { get; }

    /// <summary>Gets the deliberately bounded scope of this resource.</summary>
    public string Scope { get; }

    /// <summary>Gets the source contract that implements the resource.</summary>
    public string SourceContract { get; }
}

/// <summary>
/// Provides the four renderer-neutral teaching exhibits used by the Language Foundry.
/// </summary>
public static class LanguageFoundryExhibitCatalog
{
    private static readonly GrammarStructureDefinition TypedMap = new(
        91_001,
        "LanguageFoundryConditionalControlFlow",
        [
            new GrammarNodeDefinition(1, "IfStatement"),
            new GrammarNodeDefinition(2, "ElseIfClause"),
            new GrammarNodeDefinition(3, "ElseClause"),
            new GrammarNodeDefinition(4, "Expression"),
            new GrammarNodeDefinition(5, "Block")
        ],
        [
            new GrammarSlotDefinition(101, 1, "Condition", 4),
            new GrammarSlotDefinition(102, 1, "Body", 5),
            new GrammarSlotDefinition(103, 1, "ElseIf", 2, 0, null),
            new GrammarSlotDefinition(104, 1, "Else", 3, 0, 1),
            new GrammarSlotDefinition(201, 2, "Condition", 4),
            new GrammarSlotDefinition(202, 2, "Body", 5),
            new GrammarSlotDefinition(301, 3, "Body", 5)
        ]);

    private static readonly IReadOnlyList<LanguageFoundryGrammarResource> BoundedResources =
        Array.AsReadOnly<LanguageFoundryGrammarResource>(
        [
            new("csharp-expressions", "C# expressions", "Layered expression shapes; host supplies token identities and semantic checks.", nameof(CSharpExpressionGrammar)),
            new("csharp-types", "C# types", "Named, qualified, generic, nullable, array, and tuple type shapes.", nameof(CSharpTypeGrammar)),
            new("csharp-member-declarations", "C# member declarations", "Bounded field, property, method, constructor, and related member shapes.", nameof(CSharpDeclarationGrammar)),
            new("csharp-metadata", "C# metadata", "Attribute and selected generic-constraint shapes.", nameof(CSharpMetadataGrammar)),
            new("csharp-type-declarations", "C# type declarations", "Bounded class, struct, interface, delegate, and related declaration shapes.", nameof(CSharpTypeDeclarationGrammar)),
            new("json", "JSON", "RFC 8259 value structure; lexical validation and parsing remain host responsibilities.", nameof(JsonGrammar)),
            new("xml", "XML", "The implemented bounded XML document grammar profile.", nameof(XmlDocumentGrammar)),
            new("uri-reference", "URI references", "The implemented URI-reference grammar profile.", nameof(UriReferenceGrammar)),
            new("http-field", "HTTP field syntax", "The implemented HTTP field ABNF surface.", nameof(HttpFieldSyntaxAbnf)),
            new("sql-select", "SQL SELECT", "The implemented bounded SQL SELECT grammar profile.", nameof(SqlSelectGrammar))
        ]);

    private static readonly IReadOnlyList<LanguageFoundryExhibit> AllExhibits =
        Array.AsReadOnly<LanguageFoundryExhibit>(
        [
            new(
                "grammarai.language-foundry.production-grammar",
                "Production Grammar",
                "See how vocabulary identities become ordered production structure.",
                [
                    "Alternatives describe the available expansions.",
                    "Sequences preserve the order of produced symbols.",
                    "Recursion lets a production refer to a declared nonterminal.",
                    "An empty right-hand side represents epsilon."
                ],
                [nameof(GrammarBuilder), nameof(GrammarDefinition), nameof(GrammarRule), nameof(GrammarSymbol)]),
            new(
                "grammarai.language-foundry.typed-knowledge-map",
                "Typed Knowledge Map",
                "Inspect node kinds and typed slots that constrain relationships without owning their meaning.",
                [
                    "Node-kind identities are distinct from instance identities.",
                    "Slots declare owner, target kind, cardinality, and order.",
                    "External protocol references remain host-resolved identities.",
                    "A structure is data; it is not executable code."
                ],
                [nameof(GrammarStructureDefinition), nameof(GrammarStructureInstance), nameof(GrammarNodeDefinition), nameof(GrammarSlotDefinition)],
                TypedMap),
            new(
                "grammarai.language-foundry.bounded-resources",
                "Bounded Language Resources",
                "Compare the deliberately limited language and syntax resources implemented by GrammarAi.",
                [
                    "Each resource has an explicit supported surface.",
                    "Token identities are supplied by the consuming host where required.",
                    "A bounded grammar is not a complete language parser or compiler."
                ],
                [nameof(GrammarDefinition), nameof(GrammarProtocolReference)],
                grammarResources: BoundedResources),
            new(
                "grammarai.language-foundry.authority-boundary",
                "Authority Boundary",
                "Separate structural validity from semantic truth, trust, permission, and execution.",
                [
                    "GrammarAi validates structure within its declared contract.",
                    "ProtocolAi owns shared vocabulary identity.",
                    "Domain consumers own domain meaning and invariants.",
                    "The host owns request context, trust, policy, authorization, and execution."
                ],
                [nameof(GrammarDefinition), nameof(GrammarStructureInstance), "Host-owned policy and execution boundary"])
        ]);

    /// <summary>Gets the immutable exhibits in visitor sequence order.</summary>
    public static IReadOnlyList<LanguageFoundryExhibit> All => AllExhibits;

    /// <summary>Finds an exhibit by its stable local content identity.</summary>
    /// <param name="id">The exact, case-sensitive exhibit identity.</param>
    /// <returns>The matching exhibit, or null when the identity is not in this catalog.</returns>
    public static LanguageFoundryExhibit? Find(string id)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        return AllExhibits.FirstOrDefault(exhibit => string.Equals(exhibit.Id, id, StringComparison.Ordinal));
    }
}
