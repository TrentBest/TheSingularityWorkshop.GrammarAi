namespace TheSingularityWorkshop.GrammarAi;

/// <summary>Defines a typed relationship from one grammar node to a node or external category.</summary>
public sealed record GrammarSlotDefinition
{
    /// <summary>Source-compatible constructor for a nested GrammarAi node target.</summary>
    public GrammarSlotDefinition(ulong id, ulong ownerNodeId, string name, ulong targetNodeId,
        int minimumOccurrences = 1, int? maximumOccurrences = 1)
        : this(id, ownerNodeId, name, GrammarSlotTarget.Node(targetNodeId), minimumOccurrences, maximumOccurrences) { }

    /// <summary>Initializes a typed relationship slot.</summary>
    /// <param name="id">Stable non-zero slot identity.</param>
    /// <param name="ownerNodeId">Stable identity of the owning node definition.</param>
    /// <param name="name">Human-readable slot name.</param>
    /// <param name="target">Node or external ProtocolAi category accepted by the slot.</param>
    /// <param name="minimumOccurrences">Minimum number of relationships required.</param>
    /// <param name="maximumOccurrences">Maximum number of relationships, or null for unbounded.</param>
    /// <exception cref="ArgumentException">The name is invalid or the occurrence bounds conflict.</exception>
    /// <exception cref="ArgumentOutOfRangeException">An identity, target, or occurrence bound is invalid.</exception>
    public GrammarSlotDefinition(ulong id, ulong ownerNodeId, string name, GrammarSlotTarget target,
        int minimumOccurrences = 1, int? maximumOccurrences = 1)
    {
        if (id == 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (ownerNodeId == 0) throw new ArgumentOutOfRangeException(nameof(ownerNodeId));
        if (target.Id == 0) throw new ArgumentOutOfRangeException(nameof(target));
        if (target.Kind is not (GrammarSlotTargetKind.Node or GrammarSlotTargetKind.ExternalProtocolCategory))
            throw new ArgumentOutOfRangeException(nameof(target));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A slot name is required.", nameof(name));
        if (name.Length > GrammarLimits.MaxNameCharacters)
            throw new ArgumentException($"A slot name cannot exceed {GrammarLimits.MaxNameCharacters} characters.", nameof(name));
        if (minimumOccurrences < 0) throw new ArgumentOutOfRangeException(nameof(minimumOccurrences));
        if (maximumOccurrences is < 0) throw new ArgumentOutOfRangeException(nameof(maximumOccurrences));
        if (maximumOccurrences.HasValue && maximumOccurrences.Value < minimumOccurrences)
            throw new ArgumentException("Maximum occurrences cannot be less than minimum occurrences.", nameof(maximumOccurrences));

        Id = id;
        OwnerNodeId = ownerNodeId;
        Name = name;
        Target = target;
        MinimumOccurrences = minimumOccurrences;
        MaximumOccurrences = maximumOccurrences;
    }

    /// <summary>Gets the stable slot identity.</summary>
    public ulong Id { get; }
    /// <summary>Gets the owning node-definition identity.</summary>
    public ulong OwnerNodeId { get; }
    /// <summary>Gets the slot's human-readable name.</summary>
    public string Name { get; }
    /// <summary>Gets the typed node or external-category target.</summary>
    public GrammarSlotTarget Target { get; }
    /// <summary>Gets the node target for legacy callers; throws for an external-category slot.</summary>
    public ulong TargetNodeId => Target.Kind == GrammarSlotTargetKind.Node
        ? Target.Id
        : throw new InvalidOperationException("This slot targets an external ProtocolAi category.");
    /// <summary>Gets the external ProtocolAi category identity; throws for a node-target slot.</summary>
    public ulong TargetProtocolCategoryId => Target.Kind == GrammarSlotTargetKind.ExternalProtocolCategory
        ? Target.Id
        : throw new InvalidOperationException("This slot targets a GrammarAi node kind.");
    /// <summary>Gets the minimum number of relationships required by this slot.</summary>
    public int MinimumOccurrences { get; }
    /// <summary>Gets the maximum number of relationships, or null when unbounded.</summary>
    public int? MaximumOccurrences { get; }
}
