namespace TheSingularityWorkshop.GrammarAi;

/// <summary>
/// Defines a grammar-owned structural node kind. Its identity is separate from ProtocolAi vocabulary identities.
/// </summary>
public sealed record GrammarNodeDefinition
{
    /// <summary>
    /// Initializes a grammar-owned node kind.
    /// </summary>
    /// <param name="id">A nonzero identity unique within the containing structure.</param>
    /// <param name="name">A nonblank diagnostic name within the configured name limit.</param>
    /// <exception cref="ArgumentOutOfRangeException">Thrown when <paramref name="id"/> is zero.</exception>
    /// <exception cref="ArgumentException">Thrown when <paramref name="name"/> is blank or exceeds the configured limit.</exception>
    public GrammarNodeDefinition(ulong id, string name)
    {
        if (id == 0) throw new ArgumentOutOfRangeException(nameof(id));
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("A node name is required.", nameof(name));
        if (name.Length > GrammarLimits.MaxNameCharacters)
            throw new ArgumentException($"A node name cannot exceed {GrammarLimits.MaxNameCharacters} characters.", nameof(name));

        Id = id;
        Name = name;
    }

    /// <summary>Gets the nonzero identity owned by this grammar's structural namespace.</summary>
    public ulong Id { get; }

    /// <summary>Gets the diagnostic name of this node kind.</summary>
    public string Name { get; }
}
