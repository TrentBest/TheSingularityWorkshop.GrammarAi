# Language Foundry exhibit catalog

## Purpose and ownership

\`LanguageFoundryExhibitCatalog\` is the renderer-neutral source of the Language Foundry's four structural teaching exhibits. GrammarAi owns the structural teaching claims and the stable local exhibit content identities. The catalog deliberately does not depend on Renderer, Visualize, GUI, a browser framework, or a host runtime.

The catalog is **content, not a scene format**. It contains no geometry, transforms, camera/observer state, resource IDs, draw commands, input bindings, authorization decisions, or executable actions. A host may map its content into an existing provider-owned scene and rendering contract without asking GrammarAi to define a second scene graph.

The exhibit IDs are local GrammarAi content identities. They are not StoryBuilder destination, route, place, scene, revision, or beat identities. StoryBuilder remains the canonical owner of those narrative identities and the exported manifest.

## Visitor sequence

| Local exhibit ID | Exhibit | GrammarAi source |
|---|---|---|
| \`grammarai.language-foundry.production-grammar\` | Production Grammar | \`GrammarBuilder\`, \`GrammarDefinition\`, \`GrammarRule\`, \`GrammarSymbol\` |
| \`grammarai.language-foundry.typed-knowledge-map\` | Typed Knowledge Map | \`GrammarStructureDefinition\`, \`GrammarStructureInstance\`, node and slot definitions |
| \`grammarai.language-foundry.bounded-resources\` | Bounded Language Resources | Existing C#, JSON, XML, URI, HTTP field, and SQL SELECT grammar resources |
| \`grammarai.language-foundry.authority-boundary\` | Authority Boundary | GrammarAi structural contracts and the host-owned policy/execution boundary |

The typed-map exhibit includes a real \`GrammarStructureDefinition\` describing conditional control flow. Its \`IfStatement\` has required condition/body slots, a repeatable \`ElseIf\` slot, and an optional single \`Else\` slot. This is an actual GrammarAi schema object, not a renderer-generated illustration.

The bounded-resource exhibit references existing source contracts only. It does not claim complete C# parsing, a complete XML processor, a general-purpose SQL parser, or any language runtime.

## API

\`\`\`csharp
using TheSingularityWorkshop.GrammarAi;

IReadOnlyList<LanguageFoundryExhibit> exhibits = LanguageFoundryExhibitCatalog.All;

LanguageFoundryExhibit? exhibit =
    LanguageFoundryExhibitCatalog.Find(
        "grammarai.language-foundry.typed-knowledge-map");
\`\`\`

\`All\` preserves visitor sequence order. \ `Find\` uses exact, case-sensitive local IDs and returns null for an unknown ID. The catalog, exhibit teaching points, source-contract lists, and bounded-resource lists are immutable snapshots.

## Consumer handoff

A consumer can use each exhibit's stable local ID and typed source references to select its own manifestation. For the Language Foundry browser experience, the intended provider path is the existing Visualize \ `VisualizerSceneSnapshot\` → observer-specific frame → \ `visualize.browser-submission.v1\` export/runtime path, with Renderer selecting observer-relative representation where applicable.

The consumer/host—not GrammarAi—must:

- map exhibit content to provider-owned scene objects and explicitly resolved geometry/material resources;
- supply the authoritative observer state and obtain the selected Renderer frame;
- preserve the exact source, observer, coordinate-frame, and spatial-unit provenance supplied by those providers;
- own locomotion, collision, input/focus/capture/cancel, accessibility, spatial interaction, policy, authorization, and execution;
- pin exact provider revisions and prove its own browser/device behavior independently of provider unit tests.

The existing provider contract and evidence are tracked in [Visualize #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61) and [Renderer #42](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/42). The GrammarAi consumer replacement remains tracked in [GrammarAi #24](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/24), and StoryBuilder's canonical destination/beat handoff remains tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).

## Verification

\`tests/GrammarAi.Tests/LanguageFoundryExhibitCatalogTests.cs\` verifies:

- the four stable exhibit IDs and their visitor order;
- non-empty teaching points and source-contract references;
- the actual typed conditional-control-flow schema and slot cardinalities;
- the ten existing bounded grammar-resource references;
- exact lookup behavior and immutable catalog/content snapshots;
- the absence of renderer payload or StoryBuilder canonical-route claims in the catalog.

These tests validate the semantic content source. They do not prove a Visualize adapter, browser rendering, physical GPU output, device acceptance, public Pages deployment, or StoryBuilder publication.
