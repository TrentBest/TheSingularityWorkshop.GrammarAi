<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GrammarAi Pages — Language Foundry

**Experience class:** immersive 3D first-person environment  
**Status:** blocked prototype; the current scene adapter is rejected and is not eligible for deployment or production acceptance.  
**Owner:** GrammarAi owns the structural teaching content. StoryBuilder owns canonical destination identity, narrative canon, scene/beat references, and shared visitor navigation.

## 01 — What: the visitor experience

The intended destination is an immersive first-person structural expedition, not a conventional webpage, landing page, dashboard, tabbed explorer, or card catalogue. The visitor enters a navigable spatial environment. A small diegetic HUD, entry/pause overlays, and touch controls exist only to make that environment usable.

The visitor objective is to enter the Language Foundry, awaken three structure relays, inspect the spatial projections they reveal, then reach the authority threshold.

1. **Foundry threshold** — establish the idea that identities need an explicit structure before a system can reason about their arrangement.
2. **Production Grammar relay** — show ProtocolAi-owned terminal identities arranged by GrammarAi-owned productions: alternatives, sequences, recursion, and epsilon.
3. **Typed Knowledge Map relay** — show versioned nodes, contextual slots, cardinality, order, and external references that a host resolves in its own context.
4. **Bounded Language Resources relay** — show the intentionally limited ABNF, C#, JSON, XML, URI, HTTP field, and SQL SELECT representations.
5. **Authority threshold** — distinguish ProtocolAi identity, GrammarAi structure, CommandAi bounded proposals, HeadlessAi model-endpoint communication, FSM_Execution workflow lifecycle, and host-owned trust/authorization.

The visitor content now has a renderer-neutral source in [`LanguageFoundryExhibitCatalog`](../../LanguageFoundryExhibitCatalog.cs), covered by [`LanguageFoundryExhibitCatalogTests`](../../tests/GrammarAi.Tests/LanguageFoundryExhibitCatalogTests.cs). It exposes the four local exhibit identities in visitor order, uses the real GrammarAi typed-structure schema for the control-flow map, and references only existing bounded grammar resource contracts. It is content data—not a live parser, renderer adapter, browser scene, or execution service.

## 02 — Why: the domain boundary

GrammarAi demonstrates how externally owned identities become typed structural relationships and grammar productions. A valid structure does not establish semantic correctness, safety, authorization, or permission to execute.

- **GrammarAi:** structural grammar and typed relationship examples; no arbitrary source parsing, compilation, semantic interpretation, authorization, or execution.
- **ProtocolAi:** vocabulary identity and meaning.
- **CommandAi:** bounded command proposals; a proposal is not permission.
- **HeadlessAi:** configured model endpoint communication.
- **FSM_Execution:** workflow execution and lifecycle.
- **Host:** request context, trust, authorization, approval, and the decision to act.
- **Renderer:** observer-relative representation policy where applicable.
- **Visualize:** visualization execution, resources, and backend.

## 03 — How: ownership and implementation direction

The visitor experience must use Workshop-owned technology exclusively. **Three.js is not an acceptable dependency, fallback, CDN/import-map library, embedded runtime, or production host adapter.**

The current `docs/site/index.html` still contains a provisional Three.js implementation. That implementation is explicitly rejected as a temporary interaction/content prototype. It is not an approved rendering direction and must not be deployed, described as a Workshop-backed scene, or used as production acceptance evidence.

The replacement is coordinated in [GrammarAi issue #24](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/24):

- **GrammarAi** supplies renderer-neutral structural exhibit content and exact teaching claims.
- **Renderer** owns observer context, Event Horizon representation selection, and renderer-neutral frame output.
- **Visualize** owns scene manifestation, resource validation/lifetime, browser/native backend execution, and rendering diagnostics.
- **GUI / host** owns surface lifecycle, pointer capture, viewport, and host interaction plumbing where required.
- **StoryBuilder** owns canonical narrative identity, scene/beat references, roster placement, and shared visitor navigation.

Existing provider seams must be reused before new APIs are proposed:

- Visualize's RendererFrameAdapter now carries Renderer entity and per-part identity into the backend-neutral Visualize draw command. Retained RenderFrame image compositions are mapped through a separate IRendererImageIdMapper, not the geometry/material/instance resource-ID namespace. The mapped composition retains source bucket, content/source/observer revisions, pixel extent, and layer metadata. This provider-owned implementation is recorded in [Visualize #60](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/60).
- Visualize's versioned `visualize.browser-submission.v1` exporter/parser and browser WebGPU runtime are provider-owned and must be consumed at an immutable exact revision. The current Visualize `development` head is [`b221e398`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/b221e398e74a8bc8848e4adbf1bfb4c500938b8e). The v1 envelope carries source identity/revision/token, optional observer identity/revision, coordinate-frame identity, spatial unit, view matrices, stable entity/part identity, ordered draw commands, and logical resource snapshots.
- Visualize's generic `VisualizerSceneSnapshot` → observer-specific `VisualizerFrame` → browser v1 export path is documented in [BROWSER_LIVE_FRAME_HOST_V1.md](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BROWSER_LIVE_FRAME_HOST_V1.md). `RendererFrameSubmissionExporter.ExportSnapshot` and `Export(RendererVisualizerFrame, resources)` carry the exact Renderer source/observer/spatial sidecar into the existing v1 envelope. The provider test [VisualizerSceneBrowserSubmissionTests.cs](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/tests/TheSingularityWorkshop.Visualize.Tests/VisualizerSceneBrowserSubmissionTests.cs) verifies a museum-shaped scene, all provenance fields, stable entity/part IDs, resource mapping, and fail-closed missing-resource behavior.
- Visualize's current Pages workflow [#52027930247](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/52027930247) passed at exact `b221e398` head. That is provider-side evidence, not GrammarAi consumer/browser acceptance. The provider's deterministic C# scene-to-envelope test proves the export contract, not physical-GPU pixel quality or a live Renderer observer-refresh loop.

The earlier 2026-12-20 audit below identified a real gap between the C# provenance sidecar and browser export. Visualize has since closed that provider-side gap: `VisualizerFrameProvenance` now validates and carries observer ID/revision plus paired coordinate-frame/spatial-unit values; the exporter serializes them; the browser parser validates and preserves them. The provider-side History Museum-shaped test asserts those exact fields and rejects unresolved resources. Do not repeat the old gap claim as current status.

The remaining GrammarAi-owned work is now narrower and concrete: author a renderer-neutral exhibit scene adapter from GrammarAi structural teaching content, map stable semantic exhibit identities to provider resources/commands without copying Visualize internals, connect the authoritative host observer through Renderer, and prove the exact-pinned Renderer → Visualize browser runtime path. The provider's existing generic scene snapshot contract is sufficient; no second scene schema or renderer is needed. Visualize #61 remains open for consumer/browser evidence, Renderer #42 remains the observer/frame coordination point, and StoryBuilder's canonical destination/beat assignment and exact exported manifest remain independently required. The current Three.js prototype remains rejected; no third-party renderer or copied provider backend is acceptable.

### StoryBuilder authored-scene input

StoryBuilder has published the read-only `storybuilder.authored-scene-beat.v1` contract in [AUTHORED_SCENE_BEAT_CONTRACT.md](https://github.com/TrentBest/StoryBuilder/blob/development/docs/AUTHORED_SCENE_BEAT_CONTRACT.md), with its [normative JSON Schema](https://github.com/TrentBest/StoryBuilder/blob/development/contracts/authored-scene-beat.v1.schema.json). The contract source is [StoryBuilder commit `634a324`](https://github.com/TrentBest/StoryBuilder/commit/634a324de8ca596f513eaa774e5a3aab50569c4f); StoryBuilder's latest inspected development head is [`74f4ee5`](https://github.com/TrentBest/StoryBuilder/commit/74f4ee569a7bf35acb7f7b6daed5be1cea62209d). The contract supplies canonical scene/revision/beat identity, authored order and intent, text alternatives, event references, exact visual-asset revision references, and author-declared rights provenance.

This is an upstream narrative/authoring input—not a Visualize scene graph, geometry format, Renderer frame, or permission grant. StoryBuilder's current [destination register](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json) at the inspected StoryBuilder head `74f4ee5` still records `checkedRevision: ccb6a831` and retains the existing GrammarAI destination `grammarai-structure-engine` (`GrammarAi — The Structure Engine`) as `partial` with `canonicalRoute: null`; no canonical route/place/logical-scene/revision/beat-roster assignment or exact exported manifest snapshot/digest is recorded for GrammarAi. This is not a request to create a second destination. GrammarAi may map authored beat identities to local structural exhibits only after StoryBuilder assigns those canonical values and supplies the exact exported manifest snapshot and digest. The consumer must retain that snapshot/digest and display source and rights state where media is referenced. Until then, the visitor sequence above remains a proposed local progression, not a canonical StoryBuilder scene.

The intended 25-second silent opening has five beats: Threshold → Reveal → Demonstration → Identity → Handoff. Captions communicate essential meaning without audio. The planned visitor controls are WASD / arrow keys to move, mouse to look, left-click to activate or inspect, Escape to pause/release pointer capture, R to replay, and an accessible companion route. Reduced-motion behavior must preserve comprehension and navigation without requiring moving-camera transitions.

## 04 — See it in a minute: evidence and current limits

The earlier [Pages run #49146559327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559327) validated a provisional local scene prototype and generated an artifact. It did **not** validate the approved Workshop rendering architecture, prove a live Renderer → Visualize handoff, establish independent browser/device acceptance, or deploy the experience. Treat that artifact as historical prototype evidence only.

The replacement acceptance requires:

- a documented, versioned Visualize-owned browser capability or host-supported artifact;
- an Experience-owned, renderer-neutral scene-content input;
- a tested Renderer-to-Visualize frame handoff where observer-relative representation is applicable, preserving source identity/revision, entity and per-part identity, ordered commands, retained image compositions (or an explicit tested unsupported boundary), and resource mapping;
- deterministic tests for scene identity/revision, observer/view/viewport changes, resource validation/lifetime, cancellation/replacement, and fail-closed unsupported content as defined by the provider contract;
- independent desktop, coarse-pointer, keyboard-only, and reduced-motion browser acceptance;
- visual review for clipping, legibility, scale, contrast, and spatial orientation.

Build and artifact validation, browser acceptance, canonical narrative assignment, and deployment are separate evidence states. The repository owner has explicitly authorized Pages deployment once the experience is ready (recorded in [GrammarAi #24](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/24)); that authorization does not waive the provider, consumer, browser, provenance, or StoryBuilder acceptance gates described here.

### Publication safety gate (2026-12-14)

The Pages workflow now includes a deploy-only `workshop-rendering-publication-gate`. Before publication, it rejects the visitor entry point if the rejected Three.js module/import-map markers remain. This is a necessary safety check, not proof that the replacement renderer is present or correct. Ordinary artifact validation remains separate and may still produce a diagnostic artifact from the provisional prototype; that artifact is not eligible for deployment. Removing the markers alone is also insufficient: the versioned Visualize-owned browser capability, exact-pinned Renderer/Visualize consumer proof, independent browser/device acceptance, and StoryBuilder's canonical scene/beat assignment and exported manifest must all be satisfied.

## 05 — Choose your next step

- Follow [GrammarAi #24](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/24) for the consumer replacement.
- Follow [Visualize #61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61) for the provider-owned browser scene-content contract.
- Follow [Renderer #42](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/42) for the observer-to-frame boundary.
- Follow [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21) for canonical destination, scene/beat, roster, and return-route assignment.

Until the provider path, consumer proof, browser acceptance, and StoryBuilder canon are complete, the destination remains partial and `canonicalRoute: null`.

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

## 06 — Opening cinematic, interaction contract, and accessibility

This section makes the visitor promise concrete without claiming that the rejected prototype is production-ready. The five-beat opening is the intended, repository-specific 25-second cinematic. It is silent-first: captions carry the complete meaning, and no sound asset or audio playback is required.

| Beat | Target window | Visual / teaching action | Caption meaning |
|---|---:|---|---|
| **Threshold** | 0–4 s | Enter a dark, quiet foundry; isolated identity marks appear before any connecting structure. | A vocabulary needs identities with an owner. |
| **Reveal** | 4–9 s | Identity marks connect into a visible production path; alternatives and sequence become distinguishable. | Grammar gives identities a legal structural arrangement. |
| **Demonstration** | 9–15 s | The production relay exposes ordered productions; a typed node/slot projection reveals roles, cardinality, order, and qualified external references. | Structure can be composed, inspected, and structurally validated. |
| **Purpose / identity** | 15–20 s | The projection separates ProtocolAi-owned symbols from GrammarAi-owned relationships. | ProtocolAi defines **what**; GrammarAi describes **how**. |
| **Handoff** | 20–25 s | The projection stops at a visible authority boundary; the host remains beyond it. | A valid structure is not truth, permission, or execution. The consuming host decides what may happen. |

The timings are targets for the cinematic composition, not measured browser-performance claims. The sequence must be skippable, replayable, captioned, and understandable with audio muted. After the opening, visitor-controlled exploration—not a continuously moving camera—owns navigation.

### Interaction mode and input mapping

**First-person exploration (FPS) is the justified mode.** The visitor walks between structural exhibits and inspects them at human scale; there is no vehicle, cockpit, or simulated driving task to justify a cockpit interface.

| Visitor action | Desktop input | Touch / keyboard alternative | Semantic boundary |
|---|---|---|---|
| Move | WASD or arrow keys | On-screen directional pad | Host movement intent; no grammar execution. |
| Look | Mouse movement | Explicit left/right look controls | Host view/observer update. |
| Inspect / activate | Left-click focused exhibit | Activate button; keyboard Enter/Space on focused exhibit | A user interaction request, not authorization to execute the exhibit's subject. |
| Pause / release look capture | Escape | Visible pause control | Host lifecycle and pointer-capture responsibility. |
| Replay opening | R or visible replay control | Visible replay control | Presentation action only. |
| Read without locomotion | Tab to the accessible companion route; Enter/Space to select | Same companion route | Text-first exhibit access, not a second semantic implementation. |

The Workshop interaction boundary belongs to [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO): raw keyboard, pointer, and touch input should be translated by the host/input adapter into its supported semantic interaction contracts. GrammarAi does not own device input, pointer capture, movement, camera control, or interaction dispatch. The labels in this table are visitor-facing intent descriptions, not newly invented FSM_UserIO API names. No direct FSM_UserIO integration is claimed until a real host adapter and exact consumer test demonstrate it.

### Accessibility acceptance

The eventual published experience must provide all of the following:

- **Skip and replay:** the opening can be skipped at any time and replayed from the entry, pause, or completion state.
- **Captions and silent path:** all essential cinematic information is visible as text; sound is optional and never the sole carrier of meaning.
- **Reduced motion:** honor the prefers-reduced-motion setting; avoid forced camera travel, rapid flashes, shake, and motion-dependent comprehension. Use static transitions and preserve user-controlled movement.
- **Keyboard-only operation:** every action, overlay, exhibit, pause/resume path, and return path is reachable with visible focus and meaningful labels; Escape returns from the companion guide.
- **Touch operation:** provide reachable movement and look controls plus a distinct activation control; do not make hover or pointer lock the only way to inspect content.
- **Text companion:** provide the same four core exhibits—production grammar, typed knowledge map, bounded language resources, and authority boundary—with concise explanations and source links.
- **Legibility:** maintain readable captions, contrast, focus indicators, and a non-color-only indication of progress and selected state.

The existing index.html contains provisional entry, cinematic, touch, and text-guide markup, but it remains part of the rejected Three.js prototype. These are design/acceptance requirements, not a claim that those prototype controls have passed accessibility or browser/device acceptance. Validate the replacement against keyboard-only, coarse-pointer, reduced-motion, silent, and desktop scenarios after the approved Workshop renderer path exists.

### Contextual Workshop handoffs

The Foundry should link visitors to the owning domain rather than imply that GrammarAi implements its neighbors:

- [ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi) — canonical vocabulary and protocol identities.
- [GrammarAi consuming guide](../CONSUMING.md) — define, compose, inspect, and structurally validate grammar resources.
- [CommandAi](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi) — bounded capability and proposal contracts; proposals do not grant permission.
- [HeadlessAi](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi) — configured model-endpoint communication.
- [FSM_UserIO](https://github.com/TrentBest/FSM_UserIO) — host-owned semantic interaction boundary.
- [FSM_Execution](https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution) — workflow lifecycle and execution.
- [Renderer](https://github.com/TrentBest/TheSingularityWorkshop.Renderer) and [Visualize](https://github.com/TrentBest/TheSingularityWorkshop.Visualize) — observer-relative representation and visualization execution.

The handoff sequence must preserve the central invariant: ProtocolAi owns identity, GrammarAi owns structure, domain consumers own meaning and domain validation, and the host owns trust, policy, authorization, and execution.

### Pages artifact, deployment, and public-route state

As of this brief's 2026-12-20 checkpoint:

- The latest recorded GrammarAi Pages artifact validation is [run #50576870366](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50576870366), on source revision [df003f7](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/df003f78627747652b00627a9735b046e010782b). The run passed .NET 10 restore/build/test, entry-point and visitor-module checks, provenance-manifest generation, and artifact upload.
- The canonical branch-pair gate, rejected-renderer gate, and deployment job were skipped. This was **artifact validation, not a Pages deployment**.
- The inspected docs/site/index.html still imports Three.js from a CDN. The deploy-only rejection gate correctly prevents that prototype from being published as the Workshop experience.
- No live GrammarAi public Pages route or browser/device acceptance is claimed by this checkpoint. A public route must be recorded only after a successful authorized deployment and an independent URL/device check.
- The existing StoryBuilder destination grammarai-structure-engine remains partial with canonicalRoute null. Do not invent a route, scene identity, beat roster, or substitute destination while the canonical owner assignment and exact exported manifest snapshot/digest are missing.

Next publication milestone: consume the exact pinned Visualize browser-content contract through the applicable Renderer handoff, preserve only provenance actually supplied by those providers, obtain StoryBuilder's canonical destination/beat assignment, pass exact-head consumer and accessibility/browser acceptance, and then let the existing fail-closed publication gates decide whether the replacement is deployable. Do not remove the Three.js markers merely to make the rejection gate pass.


### Provider contract re-audit — 2026-12-26 (supersedes the 2026-12-20 gap report)

The earlier report correctly identified that Renderer sidecar fields were being dropped at browser export. Visualize has since completed that provider-side bridge. At current `development` head [`b221e398`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/b221e398e74a8bc8848e4adbf1bfb4c500938b8e):

- `VisualizerFrameProvenance` validates source, observer, coordinate-frame, and spatial-unit provenance as one coherent optional record.
- `RendererFrameSubmissionExporter` transfers the exact `RendererVisualizerFrame` sidecar into Visualize's existing browser v1 exporter.
- `VisualizerFrameSubmissionExporter.Export` emits source provenance (including coordinate frame and spatial unit) and optional observer identity/revision in `visualize.browser-submission.v1`.
- `browser-submission.mjs` validates those provenance fields, rejects incomplete source/spatial/observer combinations, and returns them in the immutable parsed snapshot.
- `VisualizerSceneBrowserSubmissionTests` composes a stable, revisioned History Museum-shaped scene, checks source/observer/spatial provenance and entity/part/resource identities in the JSON envelope, and verifies missing-resource failure.
- `BROWSER_LIVE_FRAME_HOST_V1.md` documents both the generic Experience scene-snapshot path and the Renderer-selected frame export/runtime path.

The provider-side browser contract is therefore no longer the blocker. The remaining proof boundary is consumer-side: GrammarAi must author its renderer-neutral exhibit source and adapter, connect a host-supplied observer to Renderer, export the selected frame through the exact pinned Visualize provider, and exercise the browser runtime. This must be tested independently from the provider's C# export test. Physical GPU/device quality, full FPS locomotion/collision, semantic GUI hit-testing, and host authorization remain separate responsibilities and are not claimed by the provider contract.

Visualize #61 remains open for actual consumer-produced scene/browser evidence; Renderer #42 remains the observer/frame coordination point. GrammarAi will consume these existing provider contracts, not add a competing scene schema, copy provider backend code, or infer missing provenance. StoryBuilder still owns the canonical destination/scene/beat assignment and exact exported manifest snapshot/digest. The rejected Three.js entry point remains undeployable until the GrammarAi consumer replacement and its acceptance gates are complete.
