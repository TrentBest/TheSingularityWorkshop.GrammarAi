namespace TheSingularityWorkshop.GrammarAi;

/// <summary>Language features represented by the bounded C# grammar resources.</summary>
public enum CSharpGrammarFeature
{
    /// <summary>Init-only property and indexer accessors, introduced in C# 9.</summary>
    InitOnlyAccessors,

    /// <summary>Checked user-defined unary and binary operators, introduced in C# 11.</summary>
    CheckedUserDefinedOperators
}

/// <summary>A numeric C# language version, independent of a GrammarAi grammar/schema version.</summary>
public readonly record struct CSharpLanguageVersion
{
    /// <summary>Gets the major C# language version.</summary>
    public int Major { get; }
    /// <summary>Gets the minor C# language version.</summary>
    public int Minor { get; }

    /// <summary>Initializes a numeric C# language version.</summary>
    /// <param name="major">The positive major version.</param>
    /// <param name="minor">The non-negative minor version.</param>
    /// <exception cref="ArgumentOutOfRangeException">A version component is outside its supported range.</exception>
    public CSharpLanguageVersion(int major, int minor = 0)
    {
        if (major < 1) throw new ArgumentOutOfRangeException(nameof(major));
        if (minor < 0) throw new ArgumentOutOfRangeException(nameof(minor));
        Major = major;
        Minor = minor;
    }

    /// <summary>Returns whether this language version is at least the supplied version.</summary>
    public bool IsAtLeast(int major, int minor = 0) =>
        Major > major || (Major == major && Minor >= minor);

    /// <summary>Returns the language version in its conventional C# display form.</summary>
    public override string ToString() => Minor == 0
        ? $"C# {Major}"
        : $"C# {Major}.{Minor}";
}

/// <summary>Declares the language-version baseline used to describe a bounded C# grammar resource.</summary>
/// <remarks>
/// This descriptor is deliberately separate from GrammarDefinition identity/version. It reports whether
/// selected features belong to the declared language version; it does not parse source, filter productions,
/// or certify that a partial grammar conforms to the complete C# specification.
/// </remarks>
public sealed class CSharpGrammarProfile
{
    /// <summary>Version of this profile descriptor contract.</summary>
    public const int DescriptorVersion = 1;

    /// <summary>The Workshop's current bounded C# grammar baseline.</summary>
    public static CSharpGrammarProfile WorkshopBaseline { get; } =
        new(new CSharpLanguageVersion(11));

    /// <summary>Gets the language version described by this profile.</summary>
    public CSharpLanguageVersion LanguageVersion { get; }

    /// <summary>Creates a profile for the supplied C# language version.</summary>
    /// <param name="languageVersion">Version whose selected feature availability is described.</param>
    /// <exception cref="ArgumentOutOfRangeException">The language version has an invalid major or minor component.</exception>
    public CSharpGrammarProfile(CSharpLanguageVersion languageVersion)
    {
        if (languageVersion.Major < 1 || languageVersion.Minor < 0)
            throw new ArgumentOutOfRangeException(nameof(languageVersion));
        LanguageVersion = languageVersion;
    }

    /// <summary>Reports whether a known grammar feature is available in the declared language version.</summary>
    public bool Supports(CSharpGrammarFeature feature) => feature switch
    {
        CSharpGrammarFeature.InitOnlyAccessors => LanguageVersion.IsAtLeast(9),
        CSharpGrammarFeature.CheckedUserDefinedOperators => LanguageVersion.IsAtLeast(11),
        _ => throw new ArgumentOutOfRangeException(nameof(feature), feature, "Unknown C# grammar feature.")
    };

    /// <summary>Throws when a selected grammar feature is newer than the declared language version.</summary>
    public void RequireSupported(CSharpGrammarFeature feature)
    {
        if (!Supports(feature))
            throw new NotSupportedException(
                $"{LanguageVersion} does not support the C# grammar feature '{feature}'.");
    }
}
