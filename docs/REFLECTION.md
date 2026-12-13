<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# GrammarAI Reflection

## The responsibility boundary

A vocabulary and a grammar solve different problems.

ProtocolAI owns stable vocabulary/category/member identities and globally shared vocabulary metadata. GrammarAI owns the structural relationships in which those identities may participate. A host supplies the active registry and request context, resolves external references against the selected catalog/capability snapshot, interprets proposals, applies policy, and decides whether anything may execute.

```text
ProtocolAI                 GrammarAI                    Host
WHAT                        HOW                    CONTEXT / ACTION
identities              structure & rules         interpretation
vocabulary              typed relationships       policy / authorization
owned symbols           structural validation     execution
     |                        |                         |
     +---- qualified refs ----+---- validated proposal--+
```

The separation is a package boundary and a trust boundary. A structurally valid proposal is not proof that an external identity exists, is exposed, is semantically correct, is trusted, or is authorized.

## What the implementation now contains

GrammarAI has two complementary structural representations:

1. **Production grammars** — integer-backed grammar and nonterminal identities, ordered productions, alternatives, sequences, epsilon, recursion, external ProtocolAI references, deterministic structural validation, reachability and generating-derivation analysis, unresolved-reference discovery, and deterministic diagnostic descriptions.
2. **Typed knowledge maps** — versioned node kinds and contextual slots, typed targets, required/optional/repeated cardinality, ordered graph relationships, immutable graph instances, bounded structural validation, and a deterministic integer-first proposal codec. The canonical codec emits tagged v2 relationship tuples and can read legacy v1 nested-node proposals.

The typed model keeps global vocabulary identity separate from contextual grammatical role. External category/member references are qualified; the host-supplied resolver determines membership and exposure against the request's selected catalog/capability snapshot. GrammarAI does not own that catalog, snapshot lifecycle, identifier allocation, or global memory.

The repository also contains bounded, independently composable domain resources:

- Five C# syntax/metadata resources with an explicit C# 11 baseline.
- RFC 5234 / RFC 7405 ABNF expression representation and bounded structural validation.
- RFC 3986 URI-reference component grammar.
- XML 1.0 document-structure grammar.
- RFC 9110 HTTP field-line ABNF slices for §§5.1 and 5.5.
- A 45-production dialect-neutral SQL SELECT core.
- A separate versioned observer condition and gate-transition-intent schema.

These resources are structural maps over host-owned token identities. They are not complete language implementations. Their exact production counts, source types, standards scope, tests, and limitations are maintained in the [Domain Completeness Audit](DOMAIN_COMPLETENESS.md), which is the authoritative capability ledger.

## What the tests establish—and what they do not

The test suite establishes deterministic construction, serialization, compatibility checks, bounded input behavior, graph and production invariants, qualified external-reference handling, and selected domain-resource structure. Pinned compiler-corpus tests provide evidence for representative C# dialect fixtures; they do not make GrammarAI a C# parser or establish full C# conformance.

The observer model validates a bounded, data-only declaration: candidate scope, evidence identities and types, explicit True/False/Unknown/Incomplete vocabulary, and a named transition intent. It does not evaluate CI evidence, prove provider authenticity, authorize a transition, publish an event, persist a gate, or execute a command. End-to-end consumer proof remains separate and must use the exact pinned GrammarAI definition with real consumer adapters—not duplicated test DTOs.

Likewise, a valid grammar or graph does not parse arbitrary source text, perform semantic analysis, type-check programs, invoke an LLM, translate constraints for a model provider, or execute generated output.

## Why GrammarAI avoids a ProtocolAI runtime dependency

An external reference is an address into an identity system, not an instruction to embed that system's implementation.

```text
categoryId : memberId
```

GrammarAI retains the qualified identity and the structural role in which it appears. The host resolves it against the exact context selected for the request. This preserves independent package evolution and avoids duplicating ProtocolAI's vocabulary ownership.

The same principle applies to downstream systems: GrammarAI may describe a command body or workflow-shaped structure, but CommandAI owns atomic command contracts, FSM_Execution owns workflow lifecycle and execution, HeadlessAI owns model-endpoint communication, and the host owns trust and authorization.

## Deliberate limits and next architectural pressures

The implementation is substantially broader than the original production-grammar foundation, but its limits are intentional and must remain visible:

- No general lexer, tokenizer, parser, parse tree, source-position diagnostics, or incremental error recovery.
- No general compiler, source execution engine, or semantic/type analysis.
- No complete C#, SQL, XML, HTTP, or other standards conformance claim; each resource has a bounded declared scope.
- No general ABNF source importer, parser/recognizer, or lowering adapter.
- No provider-specific constrained-decoding export or model client.
- No host-owned identity allocation, registry/catalog snapshot lifecycle, interpretation, trust, authorization, or execution.
- No observer delivery, CI evidence evaluation, subscription lifecycle, gate persistence, or command dispatch.

The next work should follow demonstrated producer/consumer needs. Add structural expressiveness only where a real independent consumer needs it; keep domain resources separately composable; and require consumer-owned tests for integration claims. Do not turn GrammarAI into a universal compiler, protocol registry, policy engine, workflow runtime, or model-provider adapter merely because those systems can consume its structures.

For the exact implemented surface and evidence, see the [Domain Completeness Audit](DOMAIN_COMPLETENESS.md), [Knowledge Mapping Model](KNOWLEDGE_MAPPING_MODEL.md), [Typed Structural Schema](STRUCTURAL_SCHEMA.md), [ABNF Representation Boundary](ABNF_REPRESENTATION_BOUNDARY.md), and [Observer Grammar](OBSERVER_GRAMMAR.md).

## Workshop principle

> **GrammarAI defines the shape of a capability without claiming ownership of the meaning, context, trust, or action that may eventually use it.**

ProtocolAI supplies identity. GrammarAI supplies structure. The host supplies context and authority.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi">ProtocolAi</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.CommandAi">CommandAi</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Execution">FSM_Execution</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>
