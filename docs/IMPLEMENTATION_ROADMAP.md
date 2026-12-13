<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# GrammarAi — Implementation and Documentation Roadmap

Purpose: living, evidence-based checklist for bringing implementation, tests, examples, and documentation to Workshop standard.

Status discipline: checked means verified in source/tests or by reproducible command. Design intention is not implementation evidence. Do not publish merely because a checklist section is complete.

## Release readiness
- **Current readiness:** Not re-scored. The 65% figure is a historical estimate from an earlier package checkpoint, not a current completeness percentage. The implementation and domain catalogue have expanded since that estimate; see the current checkpoint below.
- **Release-ready means:** coherent structural contract, tested validation, buildable examples, source-aligned docs, verified CI/package metadata, and explicit limitations.
- Publication authorization is separate from readiness.

## Current implementation checkpoint — 2026-12-13 (FPS direction)

The current `development` HEAD is `10149a2c3e712095c85a7324c4f6b0b40a56cef5`, a generated Sith evidence-only refresh whose only changed path is `assets/sith-policy.json`. The exact validated Pages source is `2d706586ec1f280f3af177c73a1b2394682852f2`; the spatial evidence-hatch implementation is `b50e622780a7048fb49ea29616eb31f46f881b59`, the Pages manifest generator/final validator is `ba3dded3460b3b79dc6f12d36fada0c3b5f46cc1`, and the experience contract is `2d706586`.

**Package and source contract**
- The source candidate is `0.1.0-alpha.3` targeting `net10.0`; the published `0.1.0-alpha.2` package is the older .NET 8 baseline. Package publication remains unauthorized.
- [Package GrammarAI run #49146253628](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253628) passed on `2d706586`: Release build, tests/coverage, pack, packaged-documentation checks, clean-consumer installation, and artifact uploads. Sith gate and NuGet publication were skipped. The later `10149a2` commit changes only generated policy evidence.
- The implemented domain comprises integer-backed production grammars; typed node/slot knowledge maps with ordered relationships and cardinality; deterministic tagged wire-v2 proposal serialization with bounded legacy v1 reads; host-supplied external-reference resolution; bounded ABNF representation; C# syntax slices; JSON, URI-reference, XML, HTTP field-line, and SQL SELECT resources; and a separate observer condition/gate-intent schema. See [DOMAIN_COMPLETENESS.md](DOMAIN_COMPLETENESS.md) for exact resource scope and non-goals.
- These resources are structural models, not parsers or full conformance implementations. GrammarAi does not tokenize or parse arbitrary source, compile grammars, perform semantic analysis, translate provider constrained-output formats, authorize actions, or execute proposals. The observer JSON codec handles GrammarAi's own bounded serialized contract; it is not a general-purpose grammar parser.

**Pages: immersive FPS only**
- The owner has explicitly retired conventional Pages portals, 2D dashboards, tabbed model explorers, and browser-native card corridors. The destination must be a navigable immersive 3D first-person environment. A diegetic HUD and entry/pause overlays are controls for that world, not a substitute webpage.
- The **Language Foundry** is a WebGL 3D FPS chamber built from procedural geometry with pinned Three.js `0.180.0`. Visitors use WASD + mouse/pointer lock, left-click three structural relays, inspect spatial holographic exhibits for production grammar, typed knowledge maps, and bounded language resources, then cross an authority threshold that distinguishes structure from permission and execution. Coarse-pointer devices receive touch movement/look/activate controls. Ornamental 3D animation stops when `prefers-reduced-motion` is enabled.
- The exact experience contract is [docs/site/EXPERIENCE.md](site/EXPERIENCE.md). The Pages workflow checks the FPS-specific entry point, verifies touch and reduced-motion affordances, rejects the old tabbed explorer, extracts the embedded scene module, runs `node --check`, and uploads the artifact.
- [GrammarAi Pages run #49146253828](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253828) passed Release restore/build/tests, FPS-specific static checks, touch/reduced-motion/experience-contract assertions, embedded module extraction, `node --check`, and Pages artifact upload. Artifact `github-pages` ID `16689940851`, 14,961 bytes, SHA-256 `0d3188b3b7aaac60edf6f9271b677b1a1342bccc26e64fb86629087a90c39470`.
- This is a **bounded local teaching scene**, not a live GrammarAi runtime, general parser, Renderer-selected frame, Visualize-backed browser scene, or production Workshop rendering pipeline. GrammarAi owns structural exhibit truth; Renderer owns observer-relative representation policy where applicable; Visualize owns visualization execution/backend. Visualize issue [#61](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/issues/61) has been asked to define the supported Experience-owned browser scene-content path; Renderer issue [#42](https://github.com/TrentBest/TheSingularityWorkshop.Renderer/issues/42) has been given the corresponding boundary handoff. Do not claim those integrations until a source-backed contract and consumer proof exist.
- Browser visual, input, accessibility, and cross-device acceptance have **not** been performed. Artifact validation is not deployment or visitor acceptance. StoryBuilder owns the shared visitor register, canonical route, scene/beat IDs, and canon. GrammarAi issue [#22](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/22) and StoryBuilder issue [#21](https://github.com/TrentBest/StoryBuilder/issues/21) contain the FPS-only owner direction and proposed Language Foundry sequence. Keep this destination partial and `canonicalRoute: null` until StoryBuilder's authored decision, browser acceptance, and owner-authorized CiAi deployment.

**Consumer evidence and remaining integration proof**
- AnyApp's `WorkshopSemanticExchange` owns a real ProtocolAi definition and GrammarAi admission grammar. Its tests prove that admitted intents resolve, known-but-unexposed `inspect.workshop`, unknown intents, and foreign-protocol intents fail closed, and a manifest containing an unadmitted intent is rejected. This is host-owned structural admission, not authorization.
- The remaining consumer proof belongs to AnyApp: a request-scoped selected catalog/capability snapshot with identity/version; resolution against that exact snapshot; stale-snapshot and wrong-category rejection; and serialize/rehydrate against the same selected snapshot. The current sample uses a static host-owned `ProtocolDefinition`. Do not add a ProtocolAi runtime dependency to GrammarAi to simulate the host registry.
- GrammarAi issue [#14](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/issues/14) still needs the real consumer-owned observer/evidence/gate proof. AnyApp's structural-admission tests do not satisfy that separate end-to-end criterion.

**Governance and release boundaries**
- Live branch inventory remains `development`, `master`, and `chore/rename-execution-adoption-doc`. [Sith Policy run #49146253576](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253576) failed because the branch count is three. This is the final publication/deployment gate; it does not stop legitimate development on `development`.
- The extra branch is the head of open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21). Its only two commits add/remove the same 31-line FSM_Execution adoption document; the useful content is already on `development`. At the latest comparison it is 2 commits ahead and 194 behind; it is **READY FOR OWNER DELETION after PR #21 is closed**. No merge, PR closure, or branch deletion was performed.
- No NuGet publication, Pages deployment, merge, branch deletion, PR closure, or `master` write occurred. Each remains separately owner-authorized.

This checkpoint replaces the stale 2026-12-07 checkpoint above the numbered audit backlog. The checklist below remains a living audit backlog: do not mark an item complete merely because a related capability exists; close it only when its stated source, test, example, documentation, and verification evidence is actually present.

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

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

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
