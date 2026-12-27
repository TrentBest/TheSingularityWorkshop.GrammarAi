using TheSingularityWorkshop.GrammarAi;
using Xunit;

namespace GrammarAi.Tests;

public sealed class LanguageFoundryExhibitCatalogTests
{
    [Fact]
    public void Catalog_exposes_four_stable_renderer_neutral_exhibits_in_visitor_order()
    {
        var exhibits = LanguageFoundryExhibitCatalog.All;

        Assert.Equal(
        [
            "grammarai.language-foundry.production-grammar",
            "grammarai.language-foundry.typed-knowledge-map",
            "grammarai.language-foundry.bounded-resources",
            "grammarai.language-foundry.authority-boundary"
        ], exhibits.Select(exhibit => exhibit.Id));

        Assert.Equal(4, exhibits.Count);
        Assert.All(exhibits, exhibit =>
        {
            Assert.False(string.IsNullOrWhiteSpace(exhibit.Title));
            Assert.False(string.IsNullOrWhiteSpace(exhibit.Purpose));
            Assert.NotEmpty(exhibit.TeachingPoints);
            Assert.NotEmpty(exhibit.SourceContracts);
        });
        Assert.Equal(4, exhibits.Select(exhibit => exhibit.Id).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Typed_knowledge_map_exhibit_uses_the_real_GrammarAi_structure_schema()
    {
        var exhibit = LanguageFoundryExhibitCatalog.Find("grammarai.language-foundry.typed-knowledge-map");

        Assert.NotNull(exhibit);
        var definition = Assert.IsType<GrammarStructureDefinition>(exhibit.StructureDefinition);
        Assert.Equal("LanguageFoundryConditionalControlFlow", definition.Name);
        Assert.Equal((uint)1, definition.Version);
        Assert.Equal(
            new[] { "IfStatement", "ElseIfClause", "ElseClause", "Expression", "Block" },
            definition.Nodes.Select(node => node.Name));
        Assert.Equal(
            new[] { "Condition", "Body", "ElseIf", "Else" },
            definition.GetSlots(1).Select(slot => slot.Name));
        Assert.Equal((0, (int?)null),
            (definition.GetSlots(1)[2].MinimumOccurrences, definition.GetSlots(1)[2].MaximumOccurrences));
        Assert.Equal((0, (int?)1),
            (definition.GetSlots(1)[3].MinimumOccurrences, definition.GetSlots(1)[3].MaximumOccurrences));
    }

    [Fact]
    public void Bounded_resources_exhibit_lists_only_existing_GrammarAi_resource_contracts()
    {
        var exhibit = LanguageFoundryExhibitCatalog.Find("grammarai.language-foundry.bounded-resources");
        Assert.NotNull(exhibit);

        Assert.Equal(
            new[]
            {
                "CSharpExpressionGrammar",
                "CSharpTypeGrammar",
                "CSharpDeclarationGrammar",
                "CSharpMetadataGrammar",
                "CSharpTypeDeclarationGrammar",
                "JsonGrammar",
                "XmlDocumentGrammar",
                "UriReferenceGrammar",
                "HttpFieldSyntaxAbnf",
                "SqlSelectGrammar"
            },
            exhibit.GrammarResources.Select(resource => resource.SourceContract));
        Assert.Equal(10, exhibit.GrammarResources.Count);
        Assert.All(exhibit.GrammarResources, resource =>
        {
            Assert.False(string.IsNullOrWhiteSpace(resource.Id));
            Assert.False(string.IsNullOrWhiteSpace(resource.Title));
            Assert.False(string.IsNullOrWhiteSpace(resource.Scope));
        });
    }

    [Fact]
    public void Exhibit_lookup_is_exact_and_rejects_blank_identity()
    {
        Assert.NotNull(LanguageFoundryExhibitCatalog.Find("grammarai.language-foundry.production-grammar"));
        Assert.Null(LanguageFoundryExhibitCatalog.Find("GrammarAi.Language-Foundry.Production-Grammar"));
        Assert.Throws<ArgumentException>(() => LanguageFoundryExhibitCatalog.Find(" "));
    }

    [Fact]
    public void Catalog_and_exhibit_content_are_immutable_snapshots()
    {
        var exhibits = Assert.IsAssignableFrom<IList<LanguageFoundryExhibit>>(LanguageFoundryExhibitCatalog.All);
        var points = Assert.IsAssignableFrom<IList<string>>(
            LanguageFoundryExhibitCatalog.All[0].TeachingPoints);

        Assert.Throws<NotSupportedException>(() => exhibits.Add(LanguageFoundryExhibitCatalog.All[0]));
        Assert.Throws<NotSupportedException>(() => points[0] = "mutated");
    }

    [Fact]
    public void Exhibit_catalog_does_not_claim_a_StoryBuilder_route_or_renderer_payload()
    {
        Assert.All(LanguageFoundryExhibitCatalog.All, exhibit =>
        {
            Assert.DoesNotContain("canonicalRoute", exhibit.SourceContracts);
            Assert.DoesNotContain("geometry", exhibit.SourceContracts, StringComparer.OrdinalIgnoreCase);
            Assert.DoesNotContain("WebGPU", exhibit.SourceContracts);
        });
    }
}
