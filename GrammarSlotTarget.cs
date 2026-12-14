namespace TheSingularityWorkshop.GrammarAi;

/// <summary>Identifies the kind of value accepted by a structural slot.</summary>
public enum GrammarSlotTargetKind : byte
{
    /// <summary>The slot accepts a nested GrammarAi node instance.</summary>
    Node = 0,
    /// <summary>The slot accepts a ProtocolAi-owned external category reference.</summary>
    ExternalProtocolCategory = 1
}

/// <summary>
/// A discriminated slot target. External category IDs are opaque ProtocolAi-owned identities;
/// GrammarAi does not resolve or allocate them.
/// </summary>
public readonly record struct GrammarSlotTarget
{
    private GrammarSlotTarget(GrammarSlotTargetKind kind, ulong id)
    {
        if (id == 0) throw new ArgumentOutOfRangeException(nameof(id));
        Kind = kind;
        Id = id;
    }

    /// <summary>Gets the target discriminator.</summary>
    public GrammarSlotTargetKind Kind { get; }
    /// <summary>Gets the non-zero identity interpreted according to <see cref="Kind"/>.</summary>
    public ulong Id { get; }

    /// <summary>Creates a target for a GrammarAi node definition.</summary>
    /// <param name="nodeDefinitionId">The non-zero node-definition identity.</param>
    public static GrammarSlotTarget Node(ulong nodeDefinitionId) =>
        new(GrammarSlotTargetKind.Node, nodeDefinitionId);

    /// <summary>Creates a target for an opaque ProtocolAi category identity.</summary>
    /// <param name="protocolCategoryId">The non-zero external category identity.</param>
    public static GrammarSlotTarget ExternalProtocolCategory(ulong protocolCategoryId) =>
        new(GrammarSlotTargetKind.ExternalProtocolCategory, protocolCategoryId);
}

/// <summary>Host-supplied resolution outcome for a qualified external protocol symbol.</summary>
public enum GrammarExternalReferenceStatus : byte
{
    /// <summary>The protocol and symbol exist and are exposed in the selected snapshot.</summary>
    ResolvedAndExposed = 0,
    /// <summary>The referenced protocol identity is unknown in the selected snapshot.</summary>
    UnknownProtocol = 1,
    /// <summary>The protocol exists but the referenced symbol identity is unknown.</summary>
    UnknownSymbol = 2,
    /// <summary>The symbol exists but is not exposed to the requesting model.</summary>
    NotExposed = 3
}

/// <summary>
/// Resolves external references against the exact host-selected catalog/capability snapshot
/// used for the model request. Implementations must not silently widen that snapshot.
/// </summary>
public interface IGrammarExternalReferenceResolver
{
    /// <summary>Resolves a qualified protocol reference within the request's selected snapshot.</summary>
    /// <param name="reference">The opaque protocol and symbol identities to resolve.</param>
    /// <returns>The resolution outcome without widening the selected capability snapshot.</returns>
    GrammarExternalReferenceStatus Resolve(GrammarProtocolReference reference);
}
