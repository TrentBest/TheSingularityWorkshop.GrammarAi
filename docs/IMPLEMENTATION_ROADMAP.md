<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# GrammarAi — Implementation and Documentation Roadmap

Purpose: living, evidence-based checklist for bringing implementation, tests, examples, and documentation to Workshop standard.

Status discipline: checked means verified in source/tests or by reproducible command. Design intention is not implementation evidence. Do not publish merely because a checklist section is complete.

## Latest implementation and evidence checkpoint — 2026-12-26

- **GrammarAi current source head:** [`e03eedf5`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/e03eedf5b8ba1653e9857ea0268514e7d44c2867) is the generated Sith evidence refresh after the visitor-catalog implementation and documentation commits. The renderer-neutral catalog source is [`e5d4cbe`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/e5d4cbea70b762f276da7cf3a45d1520579909ad), with corrected tests at [`ebc970e`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/ebc970ecd41a301360876ebec47515e27a9987a4). Package runs [#909](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/52034818809) and [#911](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/52034891708) passed Build, all tests/coverage, pack, packaged-documentation checks, and clean-consumer verification. An initial test draft failed in #908 because an xUnit 2 null assertion was assigned as a value; that was corrected before #909. NuGet publication remained skipped.
- **GrammarAi-owned visitor content increment:** [`LanguageFoundryExhibitCatalog.cs`](../LanguageFoundryExhibitCatalog.cs) now provides four stable, renderer-neutral exhibit identities and visitor-order teaching points. The typed knowledge-map exhibit uses a real `GrammarStructureDefinition`; the bounded-resource exhibit references the ten existing GrammarAi grammar/ABNF contracts. Tests in [`LanguageFoundryExhibitCatalogTests.cs`](../tests/GrammarAi.Tests/LanguageFoundryExhibitCatalogTests.cs) cover stable IDs, structure/cardinality, resource inventory, lookup, and immutable snapshots. Source commit [`e5d4cbe`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/e5d4cbea70b762f276da7cf3a45d1520579909ad); test correction [`ebc970e`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/ebc970ecd41a301360876ebec47515e27a9987a4). This is the semantic content source, not a scene graph, renderer adapter, or browser integration.
- **Current validation:** GrammarAi Pages [#70](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/52034843160) passed .NET 10 build/test, visitor module checks, provenance-manifest generation, and artifact upload on `9b268a63`; branch-pair, renderer-rejection, and deployment jobs were skipped, so this is not a deployment. The latest README/index docs commit is `2099939b`; Package GrammarAI [#915](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/52034985853) is queued and Sith Policy [#693](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/52034985799) is pending for that commit. The exact two-branch inventory remains `development` + `master`.
- **Cross-repository governance:** Visualize currently has four branches: `development`, `master`, `architecture/visualize-microbundle-delivery`, and `experience/visualize-cinematic-arrival`. Its Sith Policy run [#1447](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/52027929891) failed the permanent two-branch check. The extra branches remain owner-controlled cleanup; no branch was deleted or policy bypassed. GrammarAi itself remains exactly `development` + `master`.
- **Visualize provider contract:** the current provider development head is [`b221e398`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/b221e398e74a8bc8848e4adbf1bfb4c500938b8e). The existing `visualize.browser-submission.v1` envelope now preserves source identity/revision/token, observer identity/revision, coordinate-frame identity, and spatial unit. `RendererFrameSubmissionExporter` carries the exact Renderer sidecar into that exporter; the browser parser validates the same provenance. The provider's `VisualizerSceneBrowserSubmissionTests` verifies a History Museum-shaped scene, stable entity/part/resource identities, provenance fields, and fail-closed missing-resource behavior. See [Visualize's provider contract document](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BROWSER_LIVE_FRAME_HOST_V1.md) and [issue #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61).
- **Provider vs consumer proof:** Visualize's Pages workflow [#52027930247](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/52027930247) passed on that exact provider head. This is provider-side evidence, not GrammarAi's browser/device acceptance. GrammarAi still needs its own renderer-neutral exhibit source/adapter, host observer → Renderer selection, exact-pinned Visualize browser-runtime submission, and consumer tests. Do not copy Visualize backend code or add a competing scene schema.
- **StoryBuilder:** the `grammarai-structure-engine` destination remains partial with `canonicalRoute: null`; canonical destination/scene/beat/roster assignment and exact exported manifest snapshot/digest remain StoryBuilder-owned prerequisites. Continue through StoryBuilder #21; do not mint substitute IDs.
- **Pages safety:** `docs/site/index.html` still contains the rejected Three.js prototype. GrammarAi Pages artifact validation may run for diagnostics, but the deploy-only rejection gate must remain closed until the approved Workshop path and consumer/browser acceptance exist. No deployment is claimed.
- **Governance:** GrammarAi retains exactly `development` + `master`. NuGet publication is frozen; no package publish, master mutation, branch cleanup, or gate bypass is authorized.

## Latest implementation and evidence checkpoint — 2026-12-19

- **Language Foundry visitor brief:** docs/site/EXPERIENCE.md now records the five-beat 25-second silent-first opening, FPS input rationale, proposed FSM_UserIO host boundary, accessibility acceptance matrix, contextual Workshop handoffs, and exact Pages artifact/deployment/public-route state. This is design/acceptance documentation; the current Three.js entry point remains rejected and no GrammarAi deployment is claimed.

- **GrammarAI exact-head status:** current `development` is `149c55ab38b341f0b0949e3a22458126a6cab6c4`. Package GrammarAI [#50542523823](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50542523823) and Sith Policy [#50542523899](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50542523899) passed on parent documentation commit `f16f0f54df51178b1547b0a4233df04aebd416f6`; the current head is only the generated Sith evidence refresh. The permanent branch pair remains exactly `development` + `master`. NuGet publication remains frozen.
- **GrammarAI Pages:** artifact validation [#50542375336](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50542375336) passed on `837b4d8aeba0ab9a19acc359da22463d16c2c684`; deployment did not occur. The entry point still contains the rejected Three.js prototype, so the deploy-only rejection gate remains closed. Do not dispatch deployment against it.
- **Visualize provider progress:** current provider revision [`8aa0f83`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/8aa0f83c78fbdc9e03df7de69c8e2e1704e79c6e) passed Build/test, observer-driven Renderer → Visualize proof, Capsule proof, Sith, and Pages deployment (runs [#50551702093](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702093), [#50551702127](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702127), [#50551702104](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702104), [#50551702185](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702185), [#50551702357](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50551702357)). The browser backend now supports ordered indexed non-instanced multi-command draws in a depth-tested pass; a separate consumer accepted 81 commands through the exact pinned v1 decoder. The observer-driven Renderer → Visualize proof generates CPU/SVG artifacts, not browser GPU pixels.
- **Remaining provider boundary:** Visualize v1 preserves source identity/revision/token and view matrices/observer position, but the envelope does not yet name coordinate frame/unit or preserve Renderer observer ID/revision. The adapter's provenance sidecar currently retains source provenance only. Instanced GPU execution, retained-image pixel payloads, device-loss recovery, full FPS host lifecycle, and physical-GPU/device acceptance remain unproven. Do not duplicate Visualize or synthesize missing fields in GrammarAI.
- **StoryBuilder:** the existing `grammarai-structure-engine` record remains partial with `canonicalRoute: null`; no canonical place/logical-scene/revision/beat roster or exact exported manifest snapshot/digest has been assigned. StoryBuilder owns those identities. Continue using StoryBuilder #21; do not create substitute IDs or a duplicate destination.
- The bounded C# language-resource increment remains the latest GrammarAI-owned runtime expansion: five resources total **231 productions** (47 expression, 21 type, 98 member declaration, 40 metadata, 25 type declaration). The C# 11 syntax-family matrix and test-only Roslyn 4.11.0 dialect corpus remain structural coverage evidence, not a full parser or complete language grammar.
- The exact-pinned consumer proof remains open in GrammarAI #14 / CiAI #59. CiAI's recorded GrammarAI codec pin is wire v2; current GrammarAI development uses tagged marker v1. The consumer must explicitly select one exact source/wire contract.
- No NuGet publication, GrammarAI Pages deployment, merge, release, branch deletion, force-move, or `master` mutation occurred.

## Release readiness
- **Current readiness:** Not re-scored. The 65% figure is a historical estimate from an earlier package checkpoint, not a current completeness percentage. The implementation and domain catalogue have expanded since that estimate; see the current checkpoint below.
- **Release-ready means:** coherent structural contract, tested validation, buildable examples, source-aligned docs, verified CI/package metadata, and explicit limitations.
- Publication authorization is separate from readiness.

## Current implementation checkpoint — 2026-12-14 (Workshop-native Language Foundry)

### Latest exact-head source and documentation evidence — 2026-12-15

- Package GrammarAI [#49492728474](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49492728474) passed on exact source/docs revision [`d4e4124`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/d4e4124b03b86b4613daa2e6e73ed0717d3ecd01): Release build, tests/coverage, pack, packaged-documentation checks, clean .NET 10 consumer installation/build, and artifact upload. NuGet publication was skipped.
- Sith Policy [#49492728563](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49492728563) passed on the same exact revision. The current `development` head is [`2f13a44`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/2f13a440c300eafd149e47d01351da4831af023d); its two commits after `d4e4124` change only `assets/sith-policy.json`. No package/build test is claimed for those policy-only follow-ups.
- The package candidate remains unpublished `0.1.0-alpha.3` targeting `net10.0`; published package remains `0.1.0-alpha.2` targeting .NET 8. The permanent branch inventory is exactly `development` + `master`.
- The five bounded C# grammar resources now total 231 productions (47 expression, 21 type, 98 member declaration, 40 metadata, 25 type declaration); C# 11 is the declared baseline and the test-only Roslyn 4.11.0 corpus provides representative dialect checks, not GrammarAI parser or full-conformance proof. The source-backed syntax-family matrix is now in place; the expression slice has since gained a narrow implicit-parameter lambda family. C++ remains a separate future grammar family, with a named baseline and explicit preprocessing/template/declarator boundaries. See [GrammarAI #19](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/19#issuecomment-7728163689).
- Consumer-owned exact-pin observer proof remains open in GrammarAI #14 / CiAi #59. CiAi's pinned GrammarAI v2 codec and current development tagged v1 codec are not wire-compatible; CiAi must resolve its exact source/wire choice. StoryBuilder's canonical destination manifest and the Visualize #61 / Renderer #42 provider contracts remain prerequisites for production Pages. The local Three.js prototype remains rejected; no deployment or package publication occurred.

### Earlier exact-head source and policy evidence — 2026-12-15

- Package GrammarAI [#830](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49434108920) passed on exact source revision [`20bb92e`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/20bb92e121d095f55a4f73c8fc9bb564f0a4b83b): Release build, tests/coverage, pack, packaged-documentation-path verification, clean .NET 10 consumer installation/build, and artifact uploads.
- Sith Policy [#596](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49434108776) passed and confirmed the permanent `development` + `master` branch pair.
- Current `development` head [`9837f24`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9837f24fa64ba4df5cf5c1dea9f91160c7117556) is a policy-evidence-only refresh of `assets/sith-policy.json`; it does not alter the package source. No package run is claimed for that later metadata-only commit.
- NuGet publication was skipped. The package remains an unpublished `0.1.0-alpha.3` candidate. Pages deployment, merge, release, and `master` mutation were not performed.

### Latest Pages/provider and consumer evidence — 2026-12-15

- GrammarAi [Package GrammarAI #835](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308220) passed on exact revision [`f2139ae`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/f2139ae7761801bc45ef063367dbb39cf4ad768d): Release build, tests/coverage, pack, packaged-documentation checks, and clean .NET 10 consumer installation/build. NuGet publication was skipped.
- GrammarAi [Pages artifact #60](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308653) passed build/test, entry-point/module validation, provenance-manifest generation, and artifact upload on the same revision. The renderer-rejection and canonical-branch deployment gates and deploy job were skipped on this artifact-validation run; this is not browser acceptance or a deployment.
- [Sith Policy #601](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308252) passed. This is branch-policy evidence, not package or Pages acceptance.
- Visualize's provider adapter/provenance source at [`01a7e4b`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/01a7e4bbdbdff128c0fc6868f616e9a24d8fa41b) has passing exact-head Build/test #49433951809, Capsule Clinic #49433951479, observer-driven proof #49433951383, and Sith Policy #49433951389. These runs verify the adapter/provenance increment, not the still-missing generic Experience-owned browser scene-content/host contract.
- StoryBuilder has the authored-scene-beat v1 contract, but the existing `grammarai-structure-engine` destination still has no confirmed canonical route/scene/revision/beat assignment or exported destination manifest. GrammarAi's handoff remains open under [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21); do not invent identities or claim a completed visitor-map placement.
- The current Pages index still contains the rejected Three.js prototype. Pages artifact success is not permission to deploy it. The Visualize #61 browser-content/host contract, Renderer #42 applicable frame handoff, exact-pinned GrammarAi consumer proof, and independent browser/device acceptance remain outstanding. No deployment or package publication occurred.



The package implementation and documentation were verified on exact `development` head `b447bd6cf98d837069148bb68e4cf3ed0c91b90b`: [Package GrammarAI #49195009534](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49195009534) passed Release build, **162/162 tests**, coverage, pack, packaged-documentation-path checks, clean-consumer installation, and artifact uploads. Package artifact `16709194815`; test/coverage artifact `16709558607`. NuGet publication was skipped. [Sith Policy #49195009495](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49195009495) passed on the same head. The audited branch inventory is exactly `development` + `master`. The package/domain implementation remains the bounded structural library described in [DOMAIN_COMPLETENESS.md](DOMAIN_COMPLETENESS.md); this checkpoint separates that stable package contract from the blocked Pages experience.

### Latest domain/readiness documentation checkpoint — 2026-12-14

The current release-readiness evidence was refreshed in [commit `8b6a612`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/8b6a612ecdb1ca23c329cb8c47a9aab427f1d671). Exact-head [Package GrammarAI #49223036148](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49223036148) passed restore, Release build, tests/coverage, coverage upload, pack, packaged-documentation verification, clean .NET 10 consumer installation/build, and artifact uploads. [Sith Policy #49223036041](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49223036041) passed. The NuGet publication job was skipped; no package was published.

The refreshed [release-readiness record](RELEASE_READINESS.md) now supersedes the stale 2026-12-13 branch/PR snapshot: the current branch inventory is exactly `development` + `master`, with no open PRs returned by the repository search. The package remains an unpublished `0.1.0-alpha.3` candidate targeting `net10.0`.

The Pages work remains intentionally partial. The existing destination `grammarai-structure-engine` is retained with `canonicalRoute: null`; StoryBuilder still owns canonical place/scene/revision/beat/route assignment and the exact exported manifest snapshot. The current local Three.js prototype remains rejected and must not be deployed. Production rendering still depends on Visualize's versioned browser scene-content/resource/host contract, exact-pinned consumer tests, and independent browser/device acceptance. Visualize has implemented the Renderer adapter's per-part identity and retained-image composition/provenance mapping, plus CPU-side descriptor consistency checks; the latest focused validation runs were queued on code commit 54c4267 (the later 9bea365 commit is documentation-only), so this provider increment remains pending exact-head CI rather than accepted proof. Historical prototype artifact checks are not production-renderer evidence.

### Documentation alignment follow-up — 2026-12-14

The Knowledge Mapping Model prose had fallen behind the implemented C# resource inventory: it described only expression/type/member-declaration resources and incorrectly listed attributes and generic constraints as outside the slice. [Commit `641b91e`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/641b91ecb3d523d9dc8fd14af0eff76b35e1e00e) aligns that explanation with all five implemented resources—expression (39), type (21), member declaration (98), metadata (40), and type declaration (25)—and records the pinned test-only Roslyn 4.11.0 corpus as dialect evidence, not parser or full-conformance proof. The domain-completeness audit and typed-schema/consumer guides were cross-checked; no implementation contract changed.

Exact-head verification for this documentation commit: [Package GrammarAI #49205696491](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49205696491) passed Release build, **162/162 tests**, coverage, pack, packaged-documentation-path checks, and clean .NET 10 consumer installation/build. The package candidate remains `0.1.0-alpha.3`; publication was skipped. The library build still reports **324 warnings** (CS1591 missing public XML documentation and xUnit1026 unused theory parameters); this is a follow-up quality backlog, not a clean-warning build. The clean consumer build reported 0 warnings and 0 errors. [Sith Policy #49205696486](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49205696486) passed, and the branch pair remains `development` + `master`.

### Public API documentation sweep — exact-head evidence (2026-12-14)

A scoped XML-documentation pass now covers the typed structure schema constructors and the public proposal codec, C# language-version/profile surface, slot definition, and slot-target/external-reference contracts. The changes document existing behavior and validation boundaries; they do not change runtime semantics or suppress CS1591. The C# compiler-corpus test's unused theory-parameter warning was also corrected in [commit `2d6ba72`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/2d6ba722e211f1d7e54b4a36e72110827ed4603e).

Exact-head verification for [`0628418`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/0628418864909086574bc0fddaa376cb7d6c877a): [Package GrammarAI #49209051928](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49209051928) passed Release build, **162/162 tests**, coverage, pack, packaged-documentation checks, and clean .NET 10 consumer installation/build. The library build is down to **296 CS1591 warnings** (from 324 at the preceding documentation checkpoint); they remain visible and unsuppressed. The clean consumer build reports 0 warnings and 0 errors. [Sith Policy #49209051980](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49209051980) passed; the branch pair remains `development` + `master`. The package candidate remains `0.1.0-alpha.3`; publication was skipped.

### C# token-role documentation — exact-head evidence (2026-12-14)

The bounded C# declaration and expression token enums now describe each host-supplied token role. These comments make the vocabulary contract more explicit while preserving the boundary that GrammarAi consumes caller-supplied token identities; it does not tokenize source. Exact-head [Package GrammarAI #49214200755](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49214200755) passed on [`9565114`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9565114d77b4b80d0e575825f2b0141398a736e6): Release build, **162/162 tests**, coverage, package creation, packaged-documentation checks, and clean .NET 10 consumer installation/build with **0 warnings and 0 errors**. Public-library XML documentation warnings fell to **65**, down from 186 at the preceding verified checkpoint; no blanket suppression was introduced. [Sith Policy #49214200738](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49214200738) passed, and the branch inventory remains exactly `development` + `master`. The package candidate remains unpublished `0.1.0-alpha.3`.

### Observer contract and token-vocabulary documentation — exact-head evidence (2026-12-14)

The public observer grammar surface now has XML summaries for its protocol references, candidate scope, typed evidence values and predicates, gate-transition intent, non-success/failure behavior, evaluation state, and strict codec. The follow-up also documents each public token role in the bounded C# metadata, type-declaration, type, and RFC 8259 JSON vocabularies. These comments describe existing host-tokenization and opaque-reference boundaries; they do not claim that GrammarAi tokenizes input, parses arbitrary source, resolves semantics, or applies host policy.

Exact-head [Package GrammarAI #49211506809](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49211506809) passed on [`96ef01d`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/96ef01d6a58759f602bebfe9538071e2e3b5feee): Release build, **162/162 tests**, coverage, package creation and packaged-documentation checks, plus clean .NET 10 consumer installation/build with **0 warnings and 0 errors**. The public library build now reports **186 CS1591 warnings**, down from 244 at the previous verified checkpoint; no warning suppression was introduced. [Sith Policy #49211506853](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49211506853) passed. The package candidate remains unpublished `0.1.0-alpha.3`.

### Grammar token vocabulary completion — exact-head evidence (2026-12-14)

The public token enums for the bounded SQL SELECT, URI-reference, and XML document-structure resources now explain each token role. This removes ambiguity at the host-tokenization boundary without implying that GrammarAi performs lexical analysis. Exact-head [Package GrammarAI #49209377157](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49209377157) passed Release build, **162/162 tests**, coverage, pack, packaged-documentation checks, and clean .NET 10 consumer installation/build on [`722664f`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/722664f02eb8ad50c2ccb82b795d510b3cff9d66). The public library build now reports **244 warnings**, all remaining CS1591 documentation gaps; this is 52 fewer than the previous verified checkpoint. No warning suppression was added. Consumer build: 0 warnings, 0 errors. [Sith Policy #49209377084](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49209377084) passed; branch inventory remains `development` + `master`.

**Package and source contract**
- The source candidate is `0.1.0-alpha.3` targeting `net10.0`; the published `0.1.0-alpha.2` package remains the older .NET 8 baseline. Package publication is not authorized.
- Exact-head package evidence is [Package GrammarAI #49195009534](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49195009534): 162/162 tests passed; Release build, coverage, pack, packaged-documentation-path verification, clean-consumer installation, and artifacts passed. Artifact IDs: package `16709194815`, tests/coverage `16709558607`. NuGet publication was skipped.
- The implemented domain comprises integer-backed production grammars; typed node/slot knowledge maps with ordered relationships and cardinality; deterministic tagged proposal serialization with one current format marker and no unpublished legacy tuple reader; host-supplied external-reference resolution; bounded ABNF representation; C# syntax slices; JSON, URI-reference, XML, HTTP field-line, and SQL SELECT resources; and a separate observer condition/gate-intent schema. Exact scope and non-goals remain in [DOMAIN_COMPLETENESS.md](DOMAIN_COMPLETENESS.md).
- These resources are structural models, not parsers or full conformance implementations. GrammarAi does not tokenize or parse arbitrary source, compile grammars, perform semantic analysis, translate provider constrained-output formats, authorize actions, or execute proposals. The observer JSON codec handles GrammarAi's own bounded serialized contract; it is not a general-purpose grammar parser.

**Pages: immersive FPS only — blocked pending Workshop provider capability**
- The owner direction remains a navigable immersive first-person Language Foundry, not a conventional portal, dashboard, tabbed explorer, or card corridor. GrammarAi owns the structural exhibit content and exact teaching claims.
- **Three.js is rejected**: it must not remain as a dependency, fallback, CDN/import-map library, copied adapter, or production host. The current `docs/site/index.html` still contains the provisional prototype and has not yet been replaced. It is not eligible for deployment or production acceptance.
- The replacement must use the Workshop-owned path: Renderer owns observer-relative representation policy where applicable; Visualize owns scene manifestation, resource validation/lifetime, browser/native backend execution; GUI/host owns surface lifecycle and input plumbing; GrammarAi supplies renderer-neutral structural content. GrammarAi must not copy a provider backend or define a competing frame contract.
- Visualize's Renderer adapter had a concrete provenance defect: it dropped Renderer `SourceRevisionId`. Visualize `development` now preserves and validates that opaque revision token in the provenance sidecar, forwards it through the adapter, and tests both exact-token preservation and unprovenanced-frame behavior. Changes: [sidecar](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/d0efbc784bdfae99070bbc0209a84fd874123d16), [adapter](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/ad9db2d2002c21c5d4038621a99d11c9a9fdb949), [regression test](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/0f9b593843213fbf3b62fc780e0eb62c744bd18d), [proof documentation](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/b58a1c18ccd43408bf5f24414f39d9c4c7c3e64f). A further 2026-12-14 adapter inspection found that `RendererFrameAdapter` drops `RenderDrawCommand.PartId` (the Visualize draw-command contract has no corresponding field) and does not map retained `RenderFrame.ImageCompositions` into `VisualizerFrame.ImageCompositions`; these provider-owned gaps are tracked in [Visualize #60](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/60#issuecomment-7684151708). The provenance correction does not resolve these independent losses.
- Exact-head Visualize workflows passed: [Build and test #49179362623](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49179362623), [Renderer-to-Visualize presentation proof #49179362682](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49179362682), [Capsule Clinic proof #49179362591](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49179362591), and [Sith Policy #49179362597](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49179362597). These validate the provenance correction and existing proofs; they do **not** establish a generic browser scene-content API or end-to-end WebGPU submission.
- Source inspection still finds no generic Experience-owned browser scene-content contract: `VisualizerSceneSnapshot` is an in-process C# model; `samples/Starbase01/WebGpuRunner` is Starbase-specific; and the Renderer adapter proof targets CPU/SVG rather than browser WebGPU. [Visualize #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61) has the provider-side request and exact gap. [Renderer #42](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/42) has the provenance boundary handoff. No provider response or generic browser contract has yet been confirmed.
- GrammarAi's [experience contract](site/EXPERIENCE.md) and [README](../README.md) were corrected in commits [0864236](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/086423643377d1d9b8190f038406903939d858a6) and [2eef94e](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/2eef94e1c96cdebf2a7bae79af2098a7a64dbb69). They classify the Three.js artifact as rejected and specify the Workshop-owned acceptance path. The experience contract was refreshed again at [6dd1af8](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/6dd1af897ac21d01891b4acf22b9aa151abe0edd) to record the newly discovered part-identity/image-composition losses, the Visualize #60 provider boundary, and the owner's explicit Pages deployment authorization once acceptance is met.
- [Pages workflow #49179968853](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49179968853) passed build/tests, immersive FPS entry-point checks, embedded scene-module validation, provenance-manifest generation, and artifact upload on `0b6e1cd1bc178ea3807a4fb0bb385d2e035541dd`. Artifact `16703508651` has SHA-256 `bc93a510084124d1b6dd46e2073f82438bf04f68e98338dbedf2ac62ed2ab509`. The canonical branch-pair gate and deploy were skipped. The artifact still contains the rejected Three.js prototype. It is a build artifact only, not an approved experience and not eligible for deployment. No Pages deployment occurred.
- Browser visual/input/accessibility/cross-device acceptance has not been performed. Do not claim a live Renderer → Visualize handoff or production Workshop rendering until the provider contract, consumer integration, and browser acceptance are complete.

**StoryBuilder narrative boundary**
- StoryBuilder has published the read-only [authored scene/beat contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md), [normative schema](https://github.com/TrentBest/StoryBuilder/blob/development/contracts/authored-scene-beat.v1.schema.json), and exporter. It supplies canonical scene/revision/beat identity, authored order/intent, text alternatives, event references, exact asset revision references, and author-declared rights provenance.
- This is narrative/authoring input, not Visualize geometry, a provider scene payload, a Renderer frame, or a rights grant. GrammarAi will not invent canonical IDs or treat schema examples as assigned canon.
- StoryBuilder [#21](https://github.com/TrentBest/StoryBuilder/issues/21) now also serves as the shared ecosystem coordination index. Its 2026-12-14 owner directive asks every repository to state its one-sentence role, authoritative domain data, existing integration work, and exact evidence while preserving ownership boundaries. GrammarAI's role and evidence were reported there and in [GrammarAI #22](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/22). This shared-universe coordination does not itself assign the Language Foundry logical scene identity or provide an exact exported manifest snapshot/digest, beat mapping, and canonical place/roster/return route. Those canonical inputs remain pending. Until StoryBuilder supplies them, the local five-beat progression remains proposed and `canonicalRoute: null`.

**Upstream engineered-assembly content path**
- raWWar [#20](https://github.com/TrentBest/raWWar/issues/20) and SingularityShipBuilder [#5](https://github.com/TrentBest/SingularityShipBuilder/issues/5) now coordinate a source-backed Starbase 01 engineering seed and read-only design/build handoff. raWWar retains persistent world identity and gameplay/operational meaning; ShipBuilder owns revisioned engineering design, module composition, coordinate frames, attachment interfaces, sourced/unknown engineering properties, readiness and non-mutating build planning.
- ShipBuilder's current [implementation status](https://github.com/TrentBest/SingularityShipBuilder/blob/development/docs/IMPLEMENTATION_STATUS.md) and [BLACKOUT PROTOCOL design gap](https://github.com/TrentBest/SingularityShipBuilder/blob/development/docs/BLACKOUT_PROTOCOL_DESIGN_GAP.md) distinguish useful revisioned vessel/interior/structural/propulsion records from a unified revision-pinned assembly package. The structural resolver converts points, free vectors and nodal force/moment components into vessel-root coordinates, but model-wide member/panel normalization and boundary-condition DOF transformation remain unimplemented. The Starbase seed, accepted public handoff schema and exact revisioned manifest are not yet established by coordination issue #5.
- GrammarAi may eventually consume a pinned engineering projection as source-backed exhibit/subject data. It is not a renderer payload and does not replace Visualize's missing generic Experience-owned browser scene-content/host bridge. GrammarAi will not invent engineering DTOs, infer geometry from presentation IDs, or duplicate ShipBuilder/Visualize responsibilities.

**Consumer evidence and remaining integration proof**
- AnyApp's `WorkshopSemanticExchange` owns a real ProtocolAi definition and GrammarAi admission grammar. Its tests prove admitted intents resolve, known-but-unexposed `inspect.workshop`, unknown intents, and foreign-protocol intents fail closed, and a manifest containing an unadmitted intent is rejected. This is host-owned structural admission, not authorization.
- The remaining consumer proof belongs to AnyApp: a request-scoped selected catalog/capability snapshot with identity/version; resolution against that exact snapshot; stale-snapshot and wrong-category rejection; and serialize/rehydrate against the same selected snapshot. Do not add a ProtocolAi runtime dependency to GrammarAi to simulate the host registry.
- GrammarAi issue [#14](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/14) still needs the real consumer-owned observer/evidence/gate proof. AnyApp's structural-admission tests do not satisfy that separate end-to-end criterion.

**Governance and release boundaries**
- The owner closed redundant draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) without merging and removed its redundant branch. The current branch inventory is exactly `development` and `master`.
- [Sith Policy run #49181038597](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49181038597) passed after the owner-controlled branch cleanup.
- No NuGet publication, Pages deployment, merge, or `master` write occurred. Each remains separately owner-authorized.

This checkpoint supersedes older Pages descriptions in the numbered backlog. The checklist below remains a living audit backlog: do not mark an item complete merely because a related capability exists; close it only when its stated source, test, example, documentation, and verification evidence is actually present.

### ABNF representation and final public API documentation gaps — 2026-12-14

The public RFC 5234/RFC 7405 structural representation now documents its rule operators, case/radix/form/profile enums, validation findings, finite limits, expression node constructors and properties, rule-definition surface, and grammar-level validation contract. This describes the implemented immutable representation and structural/link validation only; it does not claim source import, parsing, recognizer evaluation, or language-membership testing.

Exact-head [Package GrammarAI #49214964465](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49214964465) passed on [53d527f](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/53d527f9f37648ffb0bb980f4bba0587af8a2038): Release build, **162/162 tests**, coverage, package creation, packaged-documentation-path checks, and clean .NET 10 consumer installation/build. The package remains unpublished 0.1.0-alpha.3; NuGet publication was skipped. The build log contained 11 remaining CS1591 warnings, all isolated to the C# profile, external slot category, and structure-instance relationship/constructor surface. Follow-up XML comments for those members are now committed on development in [cd5412f](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/cd5412f8cb421fac7eef5da0affcf8db58563864), [af4d114](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/af4d114423f1104c6297a9e84334c283a7ee8ce1), and [f9ffa0b](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/f9ffa0b7dc9d650d8408211b585f202a58dae683). Exact-head [Package GrammarAI #49215979068](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49215979068) passed on [782b41a](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/782b41a46ebaa28b151ae89e2bffc882a2c4fb08): Release build, **162/162 tests**, coverage, package creation, packaged-documentation-path checks, and clean .NET 10 consumer installation/build. The library build, test build, and consumer build each reported **0 warnings and 0 errors**; no CS1591 warnings remain at this checkpoint. Sith Policy [#49215979084](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49215979084) passed. The package artifact was uploaded for review; NuGet publication was skipped and 0.1.0-alpha.3 remains unpublished. No warning suppression was introduced.

### Final public API XML documentation sweep — exact-head verified — 2026-12-14

The follow-up XML documentation for the C# profile, external slot category, and structure-instance relationship/constructor surface is now verified. Exact-head Package GrammarAI #49215979068 passed Release build, 162/162 tests, coverage, pack, packaged-documentation checks, and clean .NET 10 consumer installation/build; all three builds reported 0 warnings and 0 errors. Sith Policy #49215979084 passed. The prior 11 CS1591 warnings are cleared without suppression. The package artifact is retained as a CI artifact only; NuGet publication remains skipped and 0.1.0-alpha.3 remains unpublished.

## Documentation-commit verification — 2026-12-15

The follow-up documentation commits have completed their exact-head gates: [Package GrammarAI #831](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459150137) and [Sith Policy #597](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459150149) passed on `52ffa85`; [Package GrammarAI #832](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459153721) and [Sith Policy #598](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459153823) passed on `22200dd`. These runs verify documentation commits only; they do not claim a new runtime-source change or supersede the source checkpoint above. NuGet publication and Pages deployment remain skipped.
## 00 — Definition of done
- [ ] Audit source tree, public API, tests, examples, project files, workflows, package metadata, and current NuGet artifact.
- [ ] Map every public type/member to purpose, invariants, validation, exceptions, and tests.
- [ ] Mark roadmap items implemented, missing, intentionally out of scope, or awaiting a decision.
- [ ] Ensure README, theory, SVGs, and examples agree with source.
- [ ] Label examples verified, source-shaped, or conceptual.
- [ ] Run restore, Release build, tests, coverage, pack, and quickstart.
- [ ] Verify links, versions, badges, license, and branch references.
- [ ] Keep master and development as the only maintained branches.
- [ ] Preserve boundary: GrammarAi describes structure; it does not execute it or own external vocabularies.

## 01 — Product contract and conceptual model
- [ ] Define GrammarAi as a provider-neutral, integer-addressed structural grammar over application-owned symbols.
- [ ] Explain WHAT/HOW/ACTION: ProtocolAi owns identity; GrammarAi owns relationships; host/adapter owns policy and execution.
- [ ] Define grammar, grammar ID, start symbol, nonterminal, terminal, protocol reference, production, rule ID, sequence, validation, and description.
- [ ] State that grammar owns its rules/nonterminals and references external identities without redefining them.
- [ ] Explain current formal model precisely; do not claim parsing, compilation, constrained decoding, or provider export unless implemented.
- [ ] Distinguish structural validity from semantic correctness, authorization, and execution permission.
- [ ] Maintain non-goals: inference, provider clients, prompt transport, compiler implementation, code generation, execution engines, GUI rendering, and provider-specific formats.

## 02 — Grammar definition and identity
- [ ] Audit GrammarBuilder, grammar definition types, GrammarSymbol, GrammarProtocolReference, rule types, constructors, and public methods.
- [ ] Specify valid grammar IDs, names, start IDs, nonterminal IDs, rule IDs, and duplicate handling.
- [ ] Specify whether zero/negative IDs are legal and test the policy.
- [ ] Define whether rule order is significant and keep build, validation, description, and future serialization consistent.
- [ ] Verify built grammars are immutable and builder mutation cannot change them.
- [ ] Define equality semantics for grammars, symbols, rules, and external references.
- [ ] Specify deterministic ordering and formatting independent of hash enumeration.
- [ ] Document build-time failures and actionable diagnostics.

## 03 — Production rules and symbol semantics
- [ ] Define the exact supported right-hand-side model: terminal, nonterminal, and whether rules support one symbol or sequences.
- [ ] Document any single-symbol limitation rather than implying arbitrary context-free productions.
- [ ] Decide how epsilon productions are represented; test or mark unsupported.
- [ ] Decide whether recursive and mutually recursive productions are supported.
- [ ] Decide whether nonterminals may have multiple productions and define alternative ordering.
- [ ] Validate that start symbol has a production.
- [ ] Validate that every internal nonterminal reference has a production.
- [x] Unreachable nonterminals are allowed at build time; `FindUnreachableNonTerminals()` reports them as non-mutating analysis findings in first-declaration order. Consumers decide whether an unused fragment is useful.
- [x] Non-generating nonterminals are allowed at build time; `FindNonGeneratingNonTerminals()` uses a cycle-safe fixed-point analysis to report symbols with no finite terminal-only derivation, independently of reachability.
- [ ] Define duplicate rule IDs, duplicate productions, and duplicate alternatives.
- [ ] Ensure terminal and nonterminal variants cannot be confused or formed into invalid states.
- [ ] Define how independent protocols may be referenced and how duplicate external references are treated.

## 04 — External protocol references and integration
- [ ] Audit GrammarProtocolReference(protocolId, symbolId) and GrammarSymbol.Terminal(...) paths.
- [ ] Confirm references do not require GrammarAi to depend on ProtocolAi's implementation assembly.
- [ ] Document that a reference identifies an external symbol but does not prove the symbol exists in a local definition.
- [ ] Decide what validation is local and what requires a host-supplied registry/resolver.
- [ ] Add cross-package integration tests where the public contract permits.
- [ ] Test malformed, duplicate, and cross-protocol references.
- [ ] Keep ownership clear when combining independent protocols.
- [ ] Verify AnyApp/ecosystem examples against actual source and branch paths.
- [ ] Maintain the [cross-repository usage map](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/blob/development/docs/ECOSYSTEM_USAGE_MAP.md): distinguish direct consumers, composition examples, carrier boundaries, legacy copies, and candidates.
- [ ] Keep the [FSM_UserIO domain definition and implementation roadmap](https://github.com/TrentBest/FSM_UserIO/blob/development/docs/IMPLEMENTATION_ROADMAP.md) aligned with GrammarAi's external-reference and host-boundary guarantees.
- [ ] Avoid upward dependencies on FSM_COS, AnyApp, providers, or UI projects.

## 05 — Structural validation
- [ ] Inventory Build and validation behavior from source; distinguish construction checks from explicit validation.
- [ ] Define invalid conditions, diagnostics, ordering, and fail-fast versus aggregate behavior.
- [ ] Test missing start productions, missing nonterminal productions, invalid IDs, duplicate IDs, malformed symbols, and empty grammars.
- [x] Unreachable nonterminals are allowed and surfaced through explicit reachability analysis; recursive cycles are traversed safely. Duplicate alternatives and unused declaration policy beyond reachability remain open.
- [ ] Use cycle-safe graph traversal if validation/inspection walks recursive relationships.
- [ ] Ensure validation terminates predictably for large or adversarial input.
- [ ] Separate structural validity from external protocol resolution.
- [ ] Ensure validation is deterministic and non-mutating.
- [ ] Document exactly what successful validation guarantees and does not guarantee.

## 06 — Self-description, comparison, and lifecycle
- [ ] Audit Describe() and determine whether output is diagnostic prose or stable machine-readable contract.
- [ ] Test stable ordering and formatting if deterministic description is promised.
- [ ] Document escaping of names/values so output cannot become ambiguous.
- [ ] Decide whether canonical representation/fingerprint is needed for equality, caching, comparison, or serialization.
- [ ] Do not treat Describe() as a wire format without an explicit tested contract.
- [ ] Decide whether grammar diff/comparison belongs in core or separate tooling.
- [ ] Document artifact lifecycle: build, inspect, validate, hand off; no hidden execution.
- [ ] Ensure visualization consumes the same grammar artifact rather than a divergent decorative model.

## 07 — Robustness and security
- [ ] Treat imported/generated grammars as untrusted data.
- [ ] Ensure references never trigger actions or grant authorization.
- [ ] Test huge rule sets, deep nesting, recursive cycles, duplicate-heavy data, and pathological names.
- [ ] Check integer overflow and recursive traversal stack risks.
- [ ] Confirm no credentials, network transport, dynamic execution, or hidden global mutable state.
- [ ] Document thread-safety only where source and tests establish it.
- [ ] Add property/fuzz-style tests for rule graphs and symbol combinations where practical.
- [ ] Record realistic limits/complexity where known; do not invent performance guarantees.

## 08 — Testing strategy
- [ ] Map every public API member and validation invariant to tests.
- [ ] Cover simple terminal production, nested nonterminals, alternatives, and multi-protocol references.
- [ ] Cover missing start symbols/productions, duplicate IDs, malformed IDs, and invalid symbol variants.
- [ ] Cover recursion and cycles according to the chosen policy.
- [ ] Test deterministic Describe() output and rule ordering.
- [ ] Test immutability and builder isolation.
- [ ] Test external-reference behavior separately from registry-level resolution.
- [ ] Ensure tests do not depend on order or machine-local settings.
- [ ] Verify coverage targets production assembly and meaningful public behavior.
- [ ] Run Release tests and record actual results.

## 09 — Examples and living demonstrations
- [ ] Verify QuickStart against source and package version.
- [ ] Provide a first-minute example building and describing a real grammar with expected output.
- [ ] Demonstrate one terminal, nested nonterminal, alternatives, independent protocols, and invalid diagnostics where supported.
- [ ] Label unsupported sequence/epsilon/recursive examples as conceptual.
- [ ] Create source-aligned SVG showing protocol-owned identity vs grammar-owned rules.
- [ ] Add lifecycle diagram: define → build → validate → describe → hand off.
- [ ] Keep assets version-controlled, accessible, legible in dark/light themes, and captioned.
- [ ] Consider a small generated or fixture-backed visualization to reduce documentation drift.
- [ ] Add troubleshooting for real validation errors and boundary misunderstandings.

## 10 — Documentation set
- [ ] Align README with Workshop sequence: ✳️ 00 identity, money-shot visual, 🟦 01 What, 🟣 02 Why, 🩵 03 How, 🟢 04 See it in a minute, 🟪 05 docs/theory.
- [ ] Keep README a concise map; move deep detail to focused documents.
- [ ] Audit CONSUMING.md, EXAMPLES.md, THEORY.md, and REFLECTION.md for accuracy, duplication, and missing topics.
- [ ] Add/maintain architecture and API/contract references with ownership and validation semantics.
- [ ] Add development/verification guide and reader-oriented documentation index.
- [ ] Explain the concept to non-coders using a concrete example of identities and allowed arrangements.
- [ ] State limits: a grammar cannot guarantee correct intent, authorization, or safe execution.
- [ ] Separate current source, released package, intended architecture, and future work.
- [ ] Verify links, snippets, commands, package version, SVGs, alt text, badges, and footer.

## 11 — Package, CI, and release gate
- [ ] Verify frameworks, package ID/version, dependencies, nullable settings, analyzers, XML docs, license, metadata, and packed README.
- [ ] Verify development dependency/artifact behavior and release dependency behavior.
- [ ] Verify branch triggers, workflow permissions, coverage, trusted publishing, and publish gates.
- [ ] Prove development CI cannot accidentally publish.
- [ ] Run restore, Release build, tests, coverage, pack, and package inspection.
- [ ] Test packed package in a clean consumer project.
- [ ] Distinguish published package version from source version.
- [ ] Verify release notes explain contract changes and limitations.
- [ ] Mark 100% only with evidence for every release criterion; publication remains a separate action.

## 12 — Decisions to resolve, not silently assume
- [ ] Is the formalism a small grammar graph or a fuller context-free grammar?
- [ ] Are right-hand sides sequences, single symbols, or both?
- [ ] Are epsilon productions, recursion, and mutual recursion required?
- [ ] Should unreachable declarations and duplicate alternatives warn or fail?
- [ ] Should external references be validated by an optional registry interface?
- [ ] What should canonical serialization/versioning look like, and which package owns it?
- [ ] Should provider exporters live in independent adapter packages?
- [ ] Which structural guarantees must hold before a host accepts model output?
- [ ] What minimum contract does AnyApp need to demonstrate semantic exchange without moving execution into GrammarAi?


### Source-to-test documentation checkpoint — 2026-12-14

The documentation index now provides a direct source-to-focused-test map for the implemented typed node/slot/schema/instance/proposal APIs and the bounded C# and cross-domain grammar resources. See [DOCUMENTATION_INDEX.md](../DOCUMENTATION_INDEX.md), **Implemented domain API and verification map**. This closes a documentation-discoverability gap only; it does not add a parser, tokenizer, semantic evaluator, or new runtime capability.

- Source/documentation commit: [`9d96bcc`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9d96bccf242a032504698e29935f1d4332c4c1b5).
- Exact-head [Package GrammarAI #820](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49225285103) passed: **162/162 tests**, Release build, coverage, pack, packaged-documentation checks, and clean .NET 10 consumer install/build; zero warnings/errors in library and consumer builds.
- Exact-head [Sith Policy #585](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49225285069) passed. NuGet publication was skipped.
- Current `development` head [`de2ba17`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/de2ba177c9a208663f64b0141d1d05405c74873e) changes only the automated Sith evidence file after the verified package/docs checkpoint. The package workflow result is for `9d96bcc`, not the later evidence-only head.
- The branch pair remains exactly `development` + `master`; the `0.1.0-alpha.3` package remains unpublished.

The next meaningful implementation milestone is a real exact-pinned consumer test at the host boundary. GrammarAi must not duplicate ProtocolAi identity, CiAi evidence adjudication, CommandAi command representation, host authorization, or Visualize/Renderer scene contracts.

## Progress log
| 2026-11-12 | Implemented the immutable RFC 5234/RFC 7405 ABNF expression model and bounded structural validator. Added focused tests for case-insensitive references, source-ordered incremental definitions, alternatives, concatenation, repetition, numeric octets, quoted-string/prose syntax, explicit grouping/options, unresolved references, and resource limits. Linked the boundary note from the README and documentation index; updated the domain audit. Package workflow [#43185449289](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/43185449289) and Sith policy [#43185449327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/43185449327) passed; NuGet publication remained skipped. Importer, parser/recognizer, CFG lowering, and HTTP grammar remain future work. | [ABNF model](../AbnfGrammarDefinition.cs) · [Tests](../tests/GrammarAi.Tests/AbnfGrammarDefinitionTests.cs) · [ABNF boundary](ABNF_REPRESENTATION_BOUNDARY.md) | Unchanged |\n| 2026-11-03 | Added `GrammarDefinition.FindUnreachableNonTerminals()`: iterative, cycle-safe reachability from the start symbol; returns distinct unreachable nonterminal IDs in first-declaration order. Unreachable fragments remain legal and are reported only as analysis findings. Added tests for declaration ordering, alternatives/sequences, mutual recursion, and epsilon; updated the type guide. CI run [#197](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/41590883080) passed build, tests, coverage, pack, documentation-path verification, clean-consumer installation, and artifact upload; the NuGet publish job was skipped. Release readiness remains unchanged. | [GrammarDefinition](../GrammarDefinition.cs) · [Tests](../tests/GrammarAi.Tests/GrammarDefinitionTests.cs) · [Type guide](../GrammarDefinition.md) | Unchanged |

| 2026-11-01 | Added explicit grammar resource bounds for rule count, per-production symbols, and aggregate production symbols; rejected default/uninitialized symbols at rule construction. Added type/UML documentation for GrammarLimits. Latest development workflow [#190](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/41281867810) passed the Release build and all 15 tests. The host-driven external protocol resolver remains in open PR [#8](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/8); no merge or publication occurred. | [GrammarLimits](../GrammarLimits.cs) · [GrammarRule](../GrammarRule.cs) · [Tests](../tests/GrammarAi.Tests/GrammarDefinitionTests.cs) · [Run #186](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/41281228647) | Readiness unchanged |

| Date | Change | Evidence | Readiness |
|---|---|---|---|
| 2026-10-18 | Initial roadmap created after reviewing README, theory, and shared documentation standard. Full source/test/CI audit remains outstanding. | [README](../README.md) · [Theory](THEORY.md) · [Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/master/DOCUMENTATION_STANDARD.md) | 35% |
| 2026-10-19 | Audited grammar construction, immutable rule snapshots, protocol-qualified terminals, recursion behavior, theory claims, tests, project metadata, and CI. Fixed push/PR workflow triggers to target only `master` and `development`; build/test execution and package inspection remain outstanding. | [GrammarDefinition.cs](../GrammarDefinition.cs) · [Grammar tests](../tests/GrammarAi.Tests/GrammarDefinitionTests.cs) · [CI workflow](../.github/workflows/build.yml) | 38% |
| 2026-10-19 | Cross-repository search confirmed AnyApp direct use, WebPage composition-level use, and FSM_UserIO/FSM_COS carrier boundaries. Added a prioritized candidate map without treating candidates as existing dependencies. | [ProtocolAi ecosystem usage map](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/blob/development/docs/ECOSYSTEM_USAGE_MAP.md) | 38% |
| 2026-10-19 | Replaced platform-dependent `AppendLine()` in `GrammarDefinition.Describe()` with an explicit LF so deterministic output matches across operating systems; workflow run 58 passed build, tests, coverage, and pack. | [GrammarDefinition.cs](../GrammarDefinition.cs) · [Grammar tests](../tests/GrammarAi.Tests/GrammarDefinitionTests.cs) · [Workflow run 58](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/39185339656) | 38% |
| 2026-10-19 | Inspection of run 59 package showed repository docs were not packed. Updated project metadata to include Markdown guides and image assets at their repository-relative paths; rebuild, package inspection, and clean-consumer verification remain pending. | [Project file](../TheSingularityWorkshop.GrammarAi.csproj) · [Workflow run 59](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/39185506948) | 38% |
| 2026-10-19 | Follow-up project-file review found the test/example exclusion globs used doubled backslashes, so they were normalized to the standard MSBuild path pattern while keeping explicit `docs/` and `docs/images/` package destinations. CI and rebuilt package verification are still pending; readiness unchanged. | [Project file](../TheSingularityWorkshop.GrammarAi.csproj) | 38% |
| 2026-10-19 | Corrected test/example exclusion globs and added a CI package-content assertion after pack: fail if no Markdown guide is present under `docs/` or if the duplicated `docs/images/docs/images/` prefix returns. The latest workflow edit is committed; successful execution and rebuilt artifact inspection are still required before readiness changes. | [Build workflow](../.github/workflows/build.yml) · [Project file](../TheSingularityWorkshop.GrammarAi.csproj) |
| 2026-10-19 | Pinned all six external GitHub Actions references to upstream-verified immutable commit SHAs. The resulting development workflow run passed build, tests, coverage upload, pack, packaged-documentation-path checks, clean-consumer installation, and artifact upload; the NuGet publish job was skipped. Three PRs remain open and extra branches remain for owner review; no branch was deleted or merged. | [Pinned workflow commit](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/4aebd3638fc18c64228de21776ff258c71e7abf7) · [CI run #39334906091](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/39334906091) · [Build workflow](../.github/workflows/build.yml) | 65% |


### Exact-head documentation verification refresh — 2026-12-14

The source-to-test documentation alignment recorded above was reconciled across the domain audit and this roadmap. The final documentation head, [`9a8c4842f0a64ae1cf362ce1f8d782fbb940eadb`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9a8c4842f0a64ae1cf362ce1f8d782fbb940eadb), passed both exact-head workflows:

- [Package GrammarAI #49228759508](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49228759508) — successful.
- [Sith Policy #49228759480](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49228759480) — successful.

The subsequent current `development` head, [`df2907059cf6a596a1eec56f6a98b56f4b9556c0`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/df2907059cf6a596a1eec56f6a98b56f4b9556c0), is an automated Sith-policy evidence refresh only; it does not change GrammarAi runtime behavior or invalidate the package verification. The branch pair remains `development` + `master`. NuGet publication remains skipped.

This checkpoint closes the documentation/evidence reconciliation for the current structural implementation. The next substantive domain milestone remains the exact-pinned consumer integration at the host boundary (GrammarAi #14); it must use real ProtocolAi/CommandAi/host adapters and preserve the existing ownership boundaries. No parser, tokenizer, semantic evaluator, authorization, or execution capability is implied by this documentation update.

---

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>


### Visualize adapter fidelity update — 2026-12-15

Visualize's provider-owned Renderer adapter now maps stable entity/part identity and retained-image compositions using an independent image-ID mapper. Image metadata preserves source bucket, content/source/observer revisions, pixel extent, and layer. The CPU frame resource planner validates metadata-bearing references against resolved payload descriptors, including repeated references. Focused tests cover invalid mapper output, stale/conflicting image metadata, legacy metadata-free construction, part identity, and provenance. See [Visualize #60](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/60) and [Visualize coordination record](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/COORDINATION.md).

The latest Visualize development head is [01a7e4b](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/01a7e4bbdbdff128c0fc6868f616e9a24d8fa41b). Its source/test chain includes [96f6131](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/96f61311df1983fb3973904f5d72caabedb7dd84), which proves matching retained-image provenance is accepted, and [dd9e0d2](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/dd9e0d271c5955ce039382fb696851486532d50b), which rejects partially populated provenance. Exact-head [Build and test #49433951809](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49433951809), [Capsule Clinic #49433951479](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49433951479), [observer-driven proof #49433951383](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49433951383), and [Sith Policy #49433951389](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/49433951389) were queued/pending at inspection. No success is claimed for these pending runs.
