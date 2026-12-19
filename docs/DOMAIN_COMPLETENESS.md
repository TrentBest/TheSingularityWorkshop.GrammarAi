<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GrammarAi domain completeness audit

**Audit scope:** current `development` implementation and documentation (snapshot 2026-12-19 UTC)  
**Current source package candidate:** `0.1.0-alpha.3` (`net10.0`); published package remains `0.1.0-alpha.2` (.NET 8)  
**Status:** integer-first typed structural mapping, versioned proposal codec, bounded ABNF representation, and multiple domain-specific grammar resources are implemented; parsing, semantic analysis, and broader host integration remain outside the core or in progress.

## Executive finding

GrammarAi's intended purpose is an AI-facing knowledge-mapping system, not a compiler or general-purpose source parser. ProtocolAi owns stable vocabulary identities; GrammarAi owns typed structural node kinds, contextual roles/slots, composition, and structural validation; the host owns identifier allocation, scope, active context, interpretation, trust, policy, and execution. The LLM proposes structures; proposals remain untrusted until validated by the host.

The implementation provides the existing production-grammar foundation and a typed graph model: immutable node/slot definitions, required/optional/repeated cardinality, ordered graph relationships, structural validation, and deterministic integer-first proposal exchange. Slots now explicitly target either GrammarAi node kinds or opaque ProtocolAi categories; relationships carry either a child instance or a qualified external protocol/member reference. The codec emits and accepts the single current tagged proposal format (marker 1). The earlier untagged development tuple shape was never published and is not retained as a legacy reader. External values fail closed without a host-supplied resolver bound to the exact request catalog/capability snapshot. The QuickStart's identifier registry remains illustrative, not a production identity service.

Cross-repository ownership: ProtocolAi owns global vocabulary/category/member identities. GrammarAi stores only opaque, qualified category/member references and owns contextual slot roles. The host resolver validates membership and exposure against the exact request catalog/capability snapshot. Global category metadata and contextual grammatical roles are distinct; GrammarAi does not duplicate the former.



See the [Knowledge Mapping Model](KNOWLEDGE_MAPPING_MODEL.md) for the intended architecture and conceptual C# control-flow mapping. Compiler/parser integrations may be useful optional adapters, but they are not the definition of GrammarAi.

This audit deliberately separates implemented behavior from capabilities that need design and implementation.

## Latest exact-head verification — 2026-12-19

- **Verified source checkpoint:** [`69d2f254`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/69d2f25494498eb1395e951226f85f9cf299efb4) is the latest policy-evidence-only source checkpoint. The latest documentation checkpoint is [`5d184ff`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/5d184ff9889cc29a2e72d5be7184e3227284d8e8); exact-head Package GrammarAI [#50542378565](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50542378565) and Sith Policy [#50542378511](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50542378511) both passed. The current development head [`0cdf83a`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/0cdf83a1c31eedc98eed9dcb7bf8f1ea5bcf42ac) is the resulting policy-evidence-only refresh. No Pages artifact run has appeared for the latest documentation checkpoint.
- **Branch policy:** the inventory is exactly `development` and `master`. [Sith Policy #50421151669](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50421151669) passed for exact documentation commit `a1a43f1`, and the generated evidence refresh advanced `development` to `69d2f254`. No branch cleanup or `master` mutation was performed.
- **Latest package verification:** [Package GrammarAI #50421151696](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50421151696) passed on exact documentation commit [`a1a43f1`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/a1a43f16b41b7f605e8233082f81c98c7de8263c). The exact-head package workflow completed successfully; NuGet publication was not performed. The later `69d2f254` policy-only refresh is not a separate package-source change. The subsequent docs-only follow-up at `5d184ff` has its own passing exact-head package and policy results.
- **Pages artifact verification:** the latest confirmed GrammarAI Pages artifact remains [#50209323403](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/50209323403) on `f23ee69`. It passed build/test, immersive entry-point checks, visitor ES-module syntax validation, exact-source provenance manifest generation, and artifact upload; publication gates and deploy were skipped. No Pages artifact run has been confirmed for `a1a43f1` or `69d2f254`. This is not browser/device acceptance or deployment.
- The five C# resources contain 231 productions (47 expression, 21 type, 98 member declaration, 40 metadata, 25 type declaration). The C# 11 syntax-family matrix is implemented in [CSharp_COVERAGE_MATRIX.md](CSharp_COVERAGE_MATRIX.md). The test-only Roslyn 4.11.0 corpus remains compiler-dialect evidence; it does not mean GrammarAI parses source or completely models C#.
- The consumer-owned observer integration in GrammarAI #14 / CiAI #59 remains open. CiAI's recorded GrammarAI source pin uses codec wire version 2, while current development uses the single tagged proposal format with marker 1. The consumer must select and prove one exact source/wire contract; GrammarAI must not simulate consumer host adapters or change its pin.
- **StoryBuilder:** the existing `grammarai-structure-engine` destination remains `partial` with `canonicalRoute: null`. StoryBuilder's current development head is [`74f4ee5`](https://github.com/TrentBest/StoryBuilder/commit/74f4ee569a7bf35acb7f7b6daed5be1cea62209d), but its destination register still records `checkedRevision: ccb6a831` and no canonical route/place/logical-scene/revision/beat assignment or exact exported manifest snapshot/digest for GrammarAI. StoryBuilder #21 remains the coordination point; GrammarAI must consume StoryBuilder's authored-scene contract and canonical identities rather than minting substitutes.
- **Visualize / Renderer:** Visualize now has a concrete versioned browser frame envelope, `visualize.browser-submission.v1`, exported by `VisualizerFrameSubmissionExporter` and consumed by a fail-closed browser decoder. Its WebGPU backend currently renders one indexed, non-instanced command; the envelope carries ordered commands, logical geometry/material/instance snapshots, source provenance, and image-composition metadata, but the current backend does not yet prove multi-command composition, instanced rendering, retained-image payload resolution, or a complete Experience-owned FPS host lifecycle. Visualize source revision [`6115fb5`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/6115fb538fe4a681d00831edcd5b063d8725b70d) passed Build and test [#50207155483](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/actions/runs/50207155483), including its headless Chromium SwiftShader WebGPU pixel-capture step; [`dbeb923`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/dbeb9239ac97f22b82751679505864eb8f318eb5) corrects the evidence wording. This is software-WebGPU sample proof, not live GrammarAI Renderer-to-browser integration or physical-GPU performance. Renderer #42 remains open; its retail-specific policy-to-frame fixture is not a GrammarAI consumer/host proof.
- The local Three.js prototype in `docs/site/index.html` remains explicitly rejected and undeployable. No NuGet publication, Pages deployment, merge, release, branch deletion, force-move, or `master` mutation occurred.

## C# and C++ language-resource direction

The five implemented C# resources—expression, type, member declaration, metadata, and type declaration—contain 231 productions in total. The declared baseline is C# 11. A test-only Roslyn 4.11.0 corpus checks representative positive snippets, selected earlier-version feature boundaries, and malformed/incomplete declarations. Roslyn is not a runtime dependency, and compiler acceptance is dialect evidence rather than proof that GrammarAI parses source or completely models C#.

The source-backed C# syntax-family coverage matrix is now implemented in [CSharp_COVERAGE_MATRIX.md](CSharp_COVERAGE_MATRIX.md). It classifies each family as represented, partial, opaque/host-owned, or not modeled, records the corresponding source/test evidence, and identifies gaps before further public grammar expansion. The matrix is a gap-ranking instrument, not a claim of complete language coverage.

C++ is a separate future grammar family, not a claim of current support. A bounded, explicitly named standard baseline (for example, C++20) can later stress recursive templates, dependent names, declarators, and preprocessing boundaries. Compiler-backed fixtures and GrammarAI structural tests must remain distinct. Preprocessing, macro expansion, name lookup, semantic analysis, and compilation remain outside GrammarAI unless separately designed and owned.

## Earlier exact-head verification — 2026-12-15

- The current package/source verification is [Package GrammarAI #830](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49434108920) on exact source revision [`20bb92e`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/20bb92e121d095f55a4f73c8fc9bb564f0a4b83b). Its Release build, test/coverage, package creation, packaged-documentation-path verification, clean .NET 10 consumer installation/build, and artifact uploads all passed. The `sith_policy_gate` and `publish_nuget` jobs in that package workflow were skipped; package publication did not occur.
- [Sith Policy #596](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49434108776) passed for the same source checkpoint and recorded exactly `development` + `master`.
- The current `development` head is [`9837f24`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9837f24fa64ba4df5cf5c1dea9f91160c7117556), a generated Sith-policy evidence refresh only. It changes `assets/sith-policy.json` to record the successful #596 evaluation; it does not change package source or tests. No package run is claimed for this evidence-only head.
- The package candidate remains unpublished `0.1.0-alpha.3` targeting `.NET 10 (net10.0)`; the published `0.1.0-alpha.2` remains the older .NET 8 package. No NuGet publication, Pages deployment, merge, release, or `master` mutation occurred.

The package workflow's green result verifies the package/source revision `20bb92e`; the later policy-only head is not mislabeled as a separately package-tested revision.

## Pages/provider evidence refresh — 2026-12-15

- Exact-head GrammarAi [Package GrammarAI #835](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308220) passed on [`f2139ae`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/f2139ae7761801bc45ef063367dbb39cf4ad768d): Release build, tests/coverage, pack, packaged-documentation checks, and clean .NET 10 consumer installation/build. NuGet publication was skipped.
- Exact-head GrammarAi [Pages artifact #60](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308653) passed static entry-point/module validation, provenance-manifest generation, and artifact upload. Deployment gates and deploy were skipped; this is not browser/device acceptance.
- [Sith Policy #601](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49460308252) passed. Package, Pages artifact, and policy evidence are separate gates.
- Visualize [`01a7e4b`](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/commit/01a7e4bbdbdff128c0fc6868f616e9a24d8fa41b) has passing Build/test #49433951809, Capsule Clinic #49433951479, observer-driven proof #49433951383, and Sith Policy #49433951389. This verifies the adapter/provenance increment only; it does not establish the reusable browser scene-content/host contract.
- StoryBuilder's existing `grammarai-structure-engine` destination still awaits its canonical route, place/logical-scene/revision/ordered-beat identities, visitor-map placement, arrival/return path, and exact exported manifest. The handoff remains tracked in [StoryBuilder #21](https://github.com/TrentBest/StoryBuilder/issues/21).
- The Pages index still contains the rejected Three.js prototype and remains ineligible for deployment. Visualize #61, Renderer #42, exact-pinned GrammarAi consumer integration, and independent browser/device acceptance remain open. No deployment or NuGet publication occurred.


## Documentation-commit verification — 2026-12-15

The two follow-up documentation commits are now independently verified:

- [Package GrammarAI #831](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459150137) passed on exact documentation revision [`52ffa85`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/52ffa858a2e0875f5a5a4fa697be0a8aa4d3968a). This closes the earlier in-progress status; the clean .NET 10 consumer verification completed successfully.
- [Sith Policy #597](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459150149) passed on the same revision.
- [Package GrammarAI #832](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459153721) passed on exact documentation revision [`22200dd`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/22200ddad78edd3cfbc1a7cd521dda9ecce00ec8).
- [Sith Policy #598](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49459153823) passed on that same revision.

These are documentation/evidence commits, not new runtime-source checkpoints. They do not supersede the exact source/package evidence above. NuGet publication, Pages deployment, merge, release, and `master` mutation remain unperformed.
## Exact-revision verification — 2026-12-14

- [Package GrammarAI #49195009534](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49195009534) passed on exact `development` head `b447bd6cf98d837069148bb68e4cf3ed0c91b90b`: Release build, **162/162 tests**, coverage, package creation, packaged-documentation-path checks, clean-consumer installation, and artifact uploads. Package artifact `16709194815`; test/coverage artifact `16709558607`. NuGet publication was skipped.
- [Sith Policy #49195009495](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49195009495) passed on that same exact head.
- The audited branch inventory is exactly `development` + `master`; no package publication or protected-branch mutation occurred.


## Latest exact-head verification — 2026-12-14

The public API documentation and implementation-alignment checkpoint is [development commit 26018a4](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/26018a4b5a0c2eaac5015a15289449e88dcf1c34). Exact-head [Package GrammarAI #49216898101](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49216898101) passed Release build, **162/162 tests**, coverage, package creation, packaged-documentation-path checks, and clean .NET 10 consumer installation/build. The library, test, and consumer builds each reported **0 warnings and 0 errors**.

The subsequent domain-audit/evidence-reference documentation update is [development commit cd339c7](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/cd339c710807b19b307945292464d946c1e487e1). Exact-head [Package GrammarAI #49217118149](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49217118149) and [Sith Policy #49217118199](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49217118199) passed. NuGet publication was skipped; `0.1.0-alpha.3` remains an unpublished candidate.

The release-readiness snapshot was reconciled in [development commit 8b6a612](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/8b6a612ecdb1ca23c329cb8c47a9aab427f1d671), and the implementation roadmap was aligned in [commit 6bd10ba](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/6bd10bac1eb4ec60fc64b35c39369c9e0ee1e681). Exact-head [Package GrammarAI #49223036148](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49223036148) passed Release build, tests/coverage, pack, packaged-documentation checks, clean .NET 10 consumer installation/build, and artifact uploads. Exact-head [Package GrammarAI #49223218006](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49223218006) passed for the subsequent roadmap documentation commit; [Sith Policy #49223218236](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49223218236) passed. These are CI artifacts only: NuGet publication was skipped.

The permanent branch inventory is exactly `development` and `master`; the second branch-search page is empty. The current repository search returned no open pull requests. No protected-branch mutation, merge, or branch deletion was performed by this workstream.

The Language Foundry remains **blocked prototype / not deployable**. Its current `docs/site/index.html` still contains the rejected Three.js prototype; the deploy-only publication guard rejects that entry point. The existing StoryBuilder destination `grammarai-structure-engine` remains `partial` with `canonicalRoute: null`; StoryBuilder still owns canonical route, place/logical-scene/revision/beat identities, visitor placement/return route, and the exact exported manifest snapshot/digest. Production rendering still requires the Visualize-owned browser scene-content/resource/host path, Renderer → Visualize identity/resource preservation where applicable, exact-pinned consumer tests, and independent browser/device acceptance. Historical prototype artifact checks are not production-renderer evidence.

This verifies documentation/build/test/package and branch-policy checkpoints, not completion of the remaining domain integration. Production ProtocolAi identity allocation and request-snapshot host integration remain host-owned consumer work; GrammarAi must not absorb them or add speculative sibling dependencies.


## Latest source-to-test documentation checkpoint — 2026-12-14

The public documentation index now maps the implemented typed knowledge-map contracts and bounded grammar resources directly to their owning source files and focused tests. See [DOCUMENTATION_INDEX.md](../DOCUMENTATION_INDEX.md), especially its **Implemented domain API and verification map**. This is a discoverability/documentation change; it does not add runtime behavior or expand the capability claims in this audit.

- Documentation commit: [`9d96bcc`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/9d96bccf242a032504698e29935f1d4332c4c1b5).
- Exact-head [Package GrammarAI #820](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49225285103) passed: Release build, **162/162 tests**, coverage upload, package creation, packaged-documentation checks, and clean .NET 10 consumer installation/build; library and consumer builds reported **0 warnings and 0 errors**.
- Exact-head [Sith Policy #585](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49225285069) passed. NuGet publication was skipped; `0.1.0-alpha.3` remains an unpublished candidate.
- Current `development` head is [`de2ba17`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/de2ba177c9a208663f64b0141d1d05405c74873e), a Sith-policy evidence-only update to `assets/sith-policy.json` recording the successful #585 evaluation. The package/test evidence above is for the immediately preceding source-and-documentation commit `9d96bcc`; no later package run is claimed.
- Branch inventory remains exactly `development` + `master`. No package publication, Pages deployment, merge, release, or protected-branch mutation occurred.

The source-to-test map complements, rather than replaces, this audit: each bounded resource's exact scope and omissions remain authoritative here. GrammarAi still does not parse arbitrary source text, tokenize input, compile grammars, perform semantic analysis, evaluate CI evidence, authorize actions, or execute proposals.

## What exists today

| Capability | Current state | Evidence / boundary |
|---|---|---|
| Integer-backed grammar identity and start symbol | Implemented | `GrammarBuilder`, `GrammarDefinition` |
| Nonterminals and ordered productions | Implemented | `GrammarRule`, `GrammarSymbol` |
| Alternative productions | Implemented | Multiple rules may share a left-hand-side nonterminal |
| Sequences | Implemented | Ordered right-hand-side symbols |
| Epsilon productions | Implemented | Empty right-hand side |
| Direct and mutual recursion | Representable | Structural construction; no parser consumes it |
| Structural validation | Implemented | Start symbol, nonterminal references, unique rule IDs, bounded collections |
| Reachability analysis | Implemented | `FindUnreachableNonTerminals` |
| Generating-derivation analysis | Implemented | `FindNonGeneratingNonTerminals`; cycle-safe reverse-dependency worklist distinguishes finite terminal derivability from mere reachability in linear time over production symbols |
| External terminal references | Implemented | `GrammarProtocolReference` |
| Host-supplied external-link discovery | Implemented | `FindUnresolvedProtocolReferences` |
| Deterministic description | Implemented | `Describe` (diagnostic only; not wire format) |
| Typed node-kind definitions | Implemented | `GrammarNodeDefinition` |
| Contextual typed slots and cardinality | Implemented | `GrammarSlotDefinition` |
| Versioned structural schema | Implemented | `GrammarStructureDefinition.Version` |
| Integer-addressed graph instances | Implemented | `GrammarNodeInstance`, `GrammarRelationship`, `GrammarStructureInstance` |
| Ordered relationships, shared nodes, and cycles | Implemented | `GrammarStructureInstance` validation and tests |
| Canonical integer-first proposal codec | Implemented | `GrammarStructureProposalCodec`; the single current tagged proposal format (marker 1); no unpublished legacy input |
| Wire and schema compatibility checks | Implemented | Current proposal marker and exact definition ID/version validation |
| Bounded proposal input and graph size | Implemented | `GrammarLimits` |
| External category slot targets and qualified external values | Implemented | `GrammarSlotTarget`, `GrammarRelationship`, `IGrammarExternalReferenceResolver`; membership/exposure remains host supplied |
| Host-owned identifier reuse example | Illustrative example | `examples/GrammarAi.QuickStart/Program.cs`; not a production registry |
| Request-snapshot-bound external resolver example | Illustrative example | `HostCatalogSnapshot` validates qualified references; `HostExchangeEnvelope` retains snapshot identity outside GrammarAi |
| Observer condition/gate-intent schema | Implemented as a separate bounded model | `ObserverGrammarDefinition` and versioned JSON codec |
| Lexical/token grammar | Not implemented | No token recognizer or lexical rule model |
| Literal terminals / token spellings | Not implemented in the generic model | Terminals are ProtocolAi references |
| Grammar import/export formats | Not implemented | No EBNF, BNF, ABNF, PEG, ANTLR, or tree-sitter importer |
| Lexer / tokenizer | Not implemented | No source-text scanning API |
| Parser / parse tree / diagnostics | Not implemented | No source-text parsing API |
| Bounded C# expression, type, declaration, attribute, and generic-constraint grammar resources | Partially implemented | `CSharpExpressionGrammar` (47 productions), `CSharpTypeGrammar` (21), `CSharpDeclarationGrammar` (98), `CSharpMetadataGrammar` (40), and `CSharpTypeDeclarationGrammar` (25); host-supplied ProtocolAi identities; opaque cross-resource references; implicit-parameter expression-bodied lambdas and explicit-type object creation included; no parser or semantic analysis |
| URI-reference grammar resource | Implemented as a bounded RFC 3986 URI-reference component grammar (26 productions) over host-owned token identities | Opaque authority/path/query/fragment tokenization and component lexical conformance remain host responsibilities; this is not an ABNF importer or full RFC validator |
| ABNF representation | Immutable typed expression model and bounded structural validator implemented; focused tests added | RFC 5234/RFC 7405 expression distinctions, case-insensitive linking, source-ordered `=` / `=/` assembly, octet forms, ASCII character/prose constraints, and node/depth budgets are represented. Source importer, parser/recognizer, and lowering adapter remain unimplemented | 
| HTTP field-line ABNF resource | Implemented as a bounded RFC 9110 sections 5.1 and 5.5 generic field-line slice | `HttpFieldSyntaxAbnf`; models field-name/token, OWS, field-value/field-content, VCHAR, and obs-text octet ranges. It does not parse bytes, validate field-specific semantics, or implement HTTP/1.1 message framing |
| XML document-structure grammar resource | Implemented as a bounded XML 1.0 document-structure grammar (19 productions) over host-owned token identities | Matching element names, lexical constraints, namespaces, entity/DTD processing, and cross-token well-formedness remain host responsibilities; this is not an XML parser or full conformance claim |
| SQL SELECT grammar resource | Implemented as a bounded 45-production dialect-neutral SELECT core | `SqlSelectGrammar`; host-supplied token identities, joins, predicates, boolean precedence, comparisons, and `IS [NOT] NULL`; not a complete SQL standard or vendor dialect |
| Common language/format catalogue | Not included | No versioned standard grammar catalogue |
| Semantic analysis / type checking | Not implemented | Must remain distinct from syntax recognition |
| Incremental parsing / error recovery | Not implemented | Requires a parser design and source-position model |
| Provider constrained-output translation | Not implemented | Belongs in explicit adapters, not the core grammar model |

## C# language profile and provenance

The current bounded C# slices declare a **C# 11 baseline** through CSharpGrammarProfile.WorkshopBaseline. The descriptor keeps the language version separate from GrammarAi's own grammar/schema versions and exposes feature availability for init-only accessors (C# 9+) and checked user-defined operators (C# 11+). The composable CSharpMetadataGrammar adds 40 productions for attribute sections/targets/qualified names/argument boundaries, generic parameter lists with optional variance markers, and representative constraint families (class/class?, struct, unmanaged, notnull, default, type, and new()). These metadata structures are separate roots for host composition; they do not resolve names or enforce declaration-specific placement, constraint ordering, or semantic satisfiability. A test-only pinned Roslyn 4.11.0 corpus now includes representative attributes and generic constraints alongside the earlier declaration fixtures. This remains metadata and compiler-dialect evidence, not a parser or full C# 11 conformance claim.

## The key formalism decision

The current production model is closest to a context-free grammar (CFG): a nonterminal expands to an ordered sequence of terminals and nonterminals, and multiple productions express alternatives.

That is a good foundational formalism, but it is not equivalent to every grammar notation or parser technology.

| Formalism / technology | What it contributes | Relationship to current model |
|---|---|---|
| BNF | Context-free production notation | Closest direct fit |
| EBNF | BNF plus grouping, optionality, repetition, and shorthand | Can be normalized into CFG productions, subject to explicit expansion limits |
| ABNF | Internet-protocol grammar notation, including lexical conventions and repetition/ranges | Needs an importer and careful terminal/byte model |
| PEG | Ordered choice and parsing-expression semantics | Not equivalent to CFG alternatives; needs its own semantic model or explicit conversion restrictions |
| Regular expressions | Regular-language recognition | Useful for lexical rules, but not a replacement for a full syntactic grammar |
| ANTLR grammars | Lexer/parser rules, modes, channels, actions, predicates | Import requires a supported subset; actions and predicates must not be executed |
| tree-sitter grammars | Incremental concrete-syntax parsing, precedence/conflict metadata, external scanners | Requires a richer adapter model; cannot be flattened blindly into current productions |

**Do not silently treat these formalisms as interchangeable.** An importer must declare its source formalism, supported subset, conversion behavior, and every unsupported or lossy construct.

## Common grammar families to support

The catalogue should be modular and versioned. It should not mean that every grammar is compiled into the core assembly.

| Priority | Grammar family | Why it matters | Important qualification |
|---|---|---|---|
| 1 | JSON | Small, bounded, ubiquitous structured data format | The RFC 8259 production grammar is implemented over host-owned token identities; lexing, parsing, and lexical conformance remain outside GrammarAi |
| 1 | URI / HTTP field syntax (ABNF) | Real-world internet protocol syntax | RFC 3986 URI-reference and bounded RFC 9110 §§5.1/5.5 generic field-line resources are implemented; HTTP/1.1 message framing and HTTP/2/3 remain separate future resources |
| 1 | XML | Common document markup and structured data | A bounded XML 1.0 document-structure grammar is implemented; XML lexical and cross-token well-formedness remain host responsibilities |
| 2 | SQL | Common query language | A bounded 45-production SELECT core is implemented; full standard/vendor dialects, lexical rules, and query semantics remain future work |
| 2 | C# | Core Workshop ecosystem language | Separate lexical grammar, syntactic grammar, contextual keywords, and semantic/compiler rules |
| 2 | JavaScript / ECMAScript | Common application and web language | Versioned specification; lexical goals and contextual parsing behavior matter |
| 2 | Python | Common general-purpose language | Indentation-sensitive lexical structure and version-specific syntax |
| 3 | Java, Go, Rust | Common compiled languages | Each needs its own versioned lexical and syntactic definition |
| 3 | YAML, TOML, Markdown | Common configuration/document formats | These have significant lexical, indentation, context, or semantic rules |
| 3 | Protocol Buffers, GraphQL, regular-expression dialects | Common schema/query/sub-language families | Dialect and version are part of grammar identity |

This catalogue distinguishes implemented bounded slices from future grammar families; it does not claim complete language or standard conformance.

## C# specifically

A usable C# grammar package needs more than a file named `CSharp.g4`.

It needs a pinned C# language version and a traceable source, and it must distinguish:

1. **Lexical grammar:** identifiers, keywords, contextual keywords, literals, operators, comments, whitespace, Unicode and escape rules.
2. **Syntactic grammar:** compilation units, namespaces, declarations, types, statements, expressions, patterns, queries, attributes, and related productions.
3. **Context-sensitive interpretation:** cases where tokenization or syntactic interpretation depends on context.
4. **Semantic/compiler rules:** name binding, overload resolution, type checking, definite assignment, accessibility, and other rules that are not simply grammar recognition.

The C# grammar can recognize syntactic structure; it cannot replace Roslyn or claim that syntactically accepted source is semantically valid C#.

The recommended first delivery is a separately versioned C# grammar resource/package with a documented language version, provenance, supported subset, and conformance corpus. A later Roslyn adapter can provide compiler-grade syntax and semantic services without making the grammar core depend on Roslyn.

## Remaining knowledge-mapping work

1. Continue coordinating category metadata with ProtocolAi. GrammarAi now consumes opaque category/member identities; ProtocolAi remains the identity owner and no category metadata is duplicated here.
2. **Completed:** define compatibility and migration policy: exact grammar definition ID/version matching; one current tagged proposal format; no unpublished legacy tuple reader; no implicit schema migration. A new compatibility generation requires a real published boundary that needs coexistence. Any cross-version schema migration is an explicit host adapter.
3. The QuickStart now demonstrates a host resolver bound to one illustrative catalog snapshot and keeps snapshot identity in a host exchange envelope. Replace the sample data with real ProtocolAi identity allocation, persistence, and cross-request context in a consuming host.
4. Continue expanding reusable domain maps from concrete consumer needs. Implemented non-C# resources now include RFC 8259 JSON, RFC 3986 URI-reference, bounded XML 1.0 document structure, RFC 9110 §§5.1/5.5 HTTP field-line ABNF, and a 45-production dialect-neutral SQL SELECT core. The immutable ABNF model supports these formal structures but still has no source importer, recognizer, or CFG lowering. HTTP/1.1 message syntax, additional SQL dialects, Python, JavaScript/TypeScript, and YAML remain future slices. The bounded C# resources remain independent structural slices, not a parser or full language conformance claim.
5. Define a stable root/entry-point and graph-profile policy only where a consuming domain requires one; the core graph model intentionally allows shared nodes and cycles.
6. Expand proposal diagnostics and adversarial tests while keeping semantic validation, authorization, and execution in the host.

## Optional grammar-resource and parser ecosystem

### A. Grammar identity and provenance

A reusable grammar needs more than an integer ID and display name. Define a versioned descriptor containing at least:

- stable grammar identity;
- grammar name and language/dialect;
- grammar version and source-language version;
- formalism (CFG, EBNF, ABNF, PEG, etc.);
- source URI, publisher, license, and retrieval/revision identity;
- encoding and lexical model;
- dependencies/imports;
- declared feature subset and unsupported constructs;
- deterministic content hash.

The descriptor must distinguish a grammar's own version from the version of the language it describes.

### B. Lexical model

Define tokens and lexical rules separately from syntactic productions. The model needs to describe token identity, spelling/pattern, trivia, precedence/longest-match behavior, modes or lexical states where supported, and source spans. Do not assume every terminal is a single ProtocolAi symbol or that every language token is a fixed string.

### C. Formalism and normalization

Choose a canonical internal representation and explicit conversion contracts. CFG normalization must preserve alternatives, sequences, epsilon, recursion, and precedence where representable. PEG ordered choice must not be silently converted into unordered CFG alternatives. ABNF byte ranges and repetition need explicit semantics.

### D. Parsing and diagnostics

A parser capability needs a defined input model, token stream, parse result/tree, source locations, diagnostics, ambiguity policy, cancellation and resource limits, and failure/error-recovery behavior. Algorithm selection (LL, LR, Earley, GLR, PEG/packrat, or a hybrid) must follow the supported formalism rather than being assumed universal.

### E. Conformance and versioning

Every bundled grammar needs:
- pinned upstream source and license review;
- language/dialect version;
- positive and negative conformance corpus;
- regression tests for known ambiguities and edge cases;
- a documented unsupported-feature list;
- reproducible import/build and content hash;
- explicit update policy.

### F. Composition and ecosystem boundaries

Keep the ownership model clear:
- ProtocolAi owns semantic vocabulary identities.
- GrammarAi owns grammar definitions, formalism metadata, composition and structural validation.
- A future lexer/parser capability consumes grammar definitions and source text.
- Roslyn, ANTLR, tree-sitter, provider APIs, and other engines belong behind explicit adapters.
- The host owns semantic interpretation, trust, authorization, and execution.

The existing observer grammar remains a separate, bounded domain schema. It should not be mistaken for a general-purpose grammar parser or be forced into the CFG model without a demonstrated need.

## Optional grammar-resource and parser roadmap

The following items describe a possible adjacent grammar-resource/parser ecosystem. They are not the implementation sequence or release gate for GrammarAi's core knowledge-mapping domain.

1. **Define optional resource contracts:** formalism taxonomy, grammar descriptor/provenance, token model, versioning, limits, and import/export contracts.
2. **Prove the pipeline with JSON:** import a pinned JSON grammar, tokenize, parse, produce a source-located tree, and run positive/negative conformance tests.
3. **Prove internet grammar support with ABNF:** URI and selected HTTP syntax, with explicit byte/character behavior and unsupported ABNF constructs.
4. **Add EBNF import and normalization:** preserve semantics and reject unsupported conversions rather than approximating silently.
5. **Add a C# grammar resource:** pin a language version and source; validate the grammar against a substantial corpus. Add a Roslyn adapter for compiler-grade syntax/semantics.
6. **Expand the catalogue:** SQL dialects, ECMAScript, Python, XML, then Java/Go/Rust and configuration/schema formats according to demand.
7. **Add optional parser-engine adapters:** PEG, ANTLR, tree-sitter, and provider constrained-output targets only where their semantics can be preserved and tested.

## Completion rule

GrammarAi's core knowledge-mapping domain is complete when its identity ownership, typed structural composition, versioned deterministic proposal contract, bounded structural validation, host integration boundary, and representative domain maps are documented and tested. A structurally valid proposal is not proof of semantic correctness, authorization, or executability.

Lexical grammars, importers, parsers, source diagnostics, Roslyn, ANTLR, and tree-sitter integrations are optional adjacent capabilities or separate adapters. They may be valuable resources, but they are **not** prerequisites for the core AI-facing knowledge-mapping domain and must not redefine GrammarAi as a compiler project.

---




### Finalizer declaration follow-up (2026-11-11)

- Extended `CSharpDeclarationGrammar` from 95 to 98 productions with a destructor nonterminal and block/expression-body finalizer alternatives.
- Added the `Tilde` token role, structural assertions, and a Roslyn C# 11 fixture covering both body forms.
- Static constructors remain representable by the existing constructor shape with host-supplied modifiers; host validation owns modifier and parameter legality.
- Finalizer name/type-context legality remains host-owned.


## SQL SELECT core: bounded dialect-neutral structural slice

`SqlSelectGrammar` adds a 45-production, dialect-neutral SELECT core over host-supplied ProtocolAi token identities. It models ordered projection lists, wildcard and expression items, a single FROM source, optional aliases, repeated INNER/LEFT OUTER/RIGHT OUTER joins with ON predicates, optional WHERE clauses, boolean AND/OR/NOT composition with explicit NOT > AND > OR precedence, parenthesized predicates, six comparison operators, optional OUTER on LEFT/RIGHT joins, and IS [NOT] NULL.

This is a reusable structural slice, not a complete SQL standard or vendor dialect. It intentionally does not claim lexical recognition, quoted-identifier or literal syntax, subqueries, grouping, ordering, aggregation, window functions, mutation statements, or dialect conformance. Tokenization, name/type resolution, operator semantics, query planning, authorization, and execution remain host responsibilities. Dialect-specific resources must pin their dialect and version rather than silently extending this shared core.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
