<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" />
  </a>
</p>

# GrammarAi — Documentation

GrammarAi has two structural representations: an integer-backed production grammar and a typed node/slot knowledge-map model. Both reference externally owned vocabulary identities; neither owns domain meaning, authorization, or execution.

## Start here

| Your goal | Read |
|---|---|
| Understand the problem and the WHAT/HOW boundary | [README](README.md) |
| Install and consume the current package/source candidate | [Consuming GrammarAi](docs/CONSUMING.md) |
| Understand the integer-first knowledge-mapping model | [Knowledge mapping model](docs/KNOWLEDGE_MAPPING_MODEL.md) |
| Review typed node/slot graphs and the current proposal contract | [Typed structural schema](docs/STRUCTURAL_SCHEMA.md) |
| See how GrammarAi could fit SingularityBot without misrepresenting current adoption | [GrammarAi and SingularityBot](docs/INTEGRATION_SINGULARITYBOT.md) |
| Find where GrammarAi can help other Workshop repositories | [Ecosystem applications](docs/ECOSYSTEM_APPLICATIONS.md) |
| Review repository-by-repository adoption decisions and coordination status | [Ecosystem adoption audit](docs/ECOSYSTEM_ADOPTION_AUDIT.md) |
| Read tailored integration proposals for specific consumers | [Consumer adoption guides](docs/ecosystem-adoption/README.md) |
| Review implemented capabilities and remaining domain gaps | [Domain completeness audit](docs/DOMAIN_COMPLETENESS.md) |
| Review the current implementation, verification evidence, and outstanding work | [Implementation and documentation roadmap](docs/IMPLEMENTATION_ROADMAP.md) |
| Review the Language Foundry Pages experience, provider boundaries, and acceptance gates | [Language Foundry experience contract](docs/site/EXPERIENCE.md) |
| Inspect the renderer-neutral Language Foundry exhibit identities and typed teaching content | [Language Foundry exhibit catalog](docs/LANGUAGE_FOUNDRY_EXHIBIT_CATALOG.md) |
| Understand the RFC 5234 / RFC 7405 ABNF model and its validation boundary | [ABNF representation](docs/ABNF_REPRESENTATION_BOUNDARY.md) |
| Understand host/LLM exchange ownership | [AI Exchange design note](docs/AI_EXCHANGE.md) |
| Define and inspect a production grammar | [Examples](docs/EXAMPLES.md) |
| See protocol identities become grammar structure | [Gallery](docs/GALLERY.md) |
| Define bounded observer conditions and gate-transition intent | [Observer grammar](docs/OBSERVER_GRAMMAR.md) |

## Theory learning path

1. [From vocabulary to language](docs/theory/01-why-grammar.md)
2. [The grammar model](docs/theory/02-grammar-model.md)
3. [Productions, recursion, and reachability](docs/theory/03-productions-recursion.md)
4. [Structural validation and ownership boundaries](docs/theory/04-validation-and-ownership.md)
5. [Worked example: a small command language](docs/theory/05-worked-example.md)
6. [Advanced implications and architectural boundaries](docs/theory/06-advanced-implications.md)

The theory pages explain concepts and map claims to current source and tests. Operational setup remains in the consuming guide; public type contracts remain in the class guides below.

## Source-level class guides

| Type | Contract and purpose | UML and use cases |
|---|---|---|
| `GrammarBuilder` | [Class guide](GrammarBuilder.md) | [UML](GrammarBuilderUML.md) |
| `GrammarDefinition` | [Class guide](GrammarDefinition.md) | [UML](GrammarDefinitionUML.md) |
| `GrammarRule` | [Class guide](GrammarRule.md) | [UML](GrammarRuleUML.md) |
| `GrammarSymbol` | [Class guide](GrammarSymbol.md) | [UML](GrammarSymbolUML.md) |
| `GrammarProtocolReference` | [Class guide](GrammarProtocolReference.md) | [UML](GrammarProtocolReferenceUML.md) |

## Implemented domain API and verification map

The umbrella guides explain the models; the source and focused tests below define the implemented resource boundaries. These are structural definitions and validators, not source parsers or execution engines.

### Typed knowledge-map API

| Contract | Implementation | Focused verification |
|---|---|---|
| Node-kind identity and descriptors | [GrammarNodeDefinition.cs](GrammarNodeDefinition.cs) | [GrammarStructureDefinitionTests.cs](tests/GrammarAi.Tests/GrammarStructureDefinitionTests.cs) |
| Contextual slots, target kinds, and qualified external references | [GrammarSlotDefinition.cs](GrammarSlotDefinition.cs) · [GrammarSlotTarget.cs](GrammarSlotTarget.cs) · [GrammarProtocolReference.cs](GrammarProtocolReference.cs) | [GrammarStructureDefinitionTests.cs](tests/GrammarAi.Tests/GrammarStructureDefinitionTests.cs) · [GrammarStructureInstanceTests.cs](tests/GrammarAi.Tests/GrammarStructureInstanceTests.cs) |
| Versioned schema composition | [GrammarStructureDefinition.cs](GrammarStructureDefinition.cs) | [GrammarStructureDefinitionTests.cs](tests/GrammarAi.Tests/GrammarStructureDefinitionTests.cs) |
| Bounded ordered graph instances | [GrammarStructureInstance.cs](GrammarStructureInstance.cs) | [GrammarStructureInstanceTests.cs](tests/GrammarAi.Tests/GrammarStructureInstanceTests.cs) |
| Deterministic integer-first proposal wire contract | [GrammarStructureProposalCodec.cs](GrammarStructureProposalCodec.cs) | [GrammarStructureInstanceTests.cs](tests/GrammarAi.Tests/GrammarStructureInstanceTests.cs) |
| Resource limits | [GrammarLimits.cs](GrammarLimits.cs) | [GrammarStructureDefinitionTests.cs](tests/GrammarAi.Tests/GrammarStructureDefinitionTests.cs) · [GrammarStructureInstanceTests.cs](tests/GrammarAi.Tests/GrammarStructureInstanceTests.cs) |

### Bounded grammar and language resources

| Resource | Implementation | Focused verification / contract |
|---|---|---|
| C# expression, type, member, metadata, and type-declaration slices | [CSharpExpressionGrammar.cs](CSharpExpressionGrammar.cs) · [CSharpTypeGrammar.cs](CSharpTypeGrammar.cs) · [CSharpDeclarationGrammar.cs](CSharpDeclarationGrammar.cs) · [CSharpMetadataGrammar.cs](CSharpMetadataGrammar.cs) · [CSharpTypeDeclarationGrammar.cs](CSharpTypeDeclarationGrammar.cs) | [C# grammar profile](docs/CSharp_GRAMMAR_PROFILE.md) · [C# source-backed coverage matrix](docs/CSharp_COVERAGE_MATRIX.md) · [C# compiler corpus](tests/GrammarAi.Tests/CSharp11CompilerCorpusTests.cs) |
| C# language-version descriptor | [CSharpGrammarProfile.cs](CSharpGrammarProfile.cs) | [CSharpGrammarProfileTests.cs](tests/GrammarAi.Tests/CSharpGrammarProfileTests.cs) |
| RFC 5234 / RFC 7405 ABNF expression model | [AbnfGrammarDefinition.cs](AbnfGrammarDefinition.cs) | [AbnfGrammarDefinitionTests.cs](tests/GrammarAi.Tests/AbnfGrammarDefinitionTests.cs) · [ABNF boundary](docs/ABNF_REPRESENTATION_BOUNDARY.md) |
| RFC 9110 HTTP field-line slice | [HttpFieldSyntaxAbnf.cs](HttpFieldSyntaxAbnf.cs) | [HttpFieldSyntaxAbnfTests.cs](tests/GrammarAi.Tests/HttpFieldSyntaxAbnfTests.cs) |
| RFC 8259 JSON grammar | [JsonGrammar.cs](JsonGrammar.cs) | [JsonGrammarTests.cs](tests/GrammarAi.Tests/JsonGrammarTests.cs) |
| RFC 3986 URI-reference grammar | [UriReferenceGrammar.cs](UriReferenceGrammar.cs) | [UriReferenceGrammarTests.cs](tests/GrammarAi.Tests/UriReferenceGrammarTests.cs) |
| XML 1.0 document-structure slice | [XmlDocumentGrammar.cs](XmlDocumentGrammar.cs) | [XmlDocumentGrammarTests.cs](tests/GrammarAi.Tests/XmlDocumentGrammarTests.cs) |
| Dialect-neutral SQL SELECT slice | [SqlSelectGrammar.cs](SqlSelectGrammar.cs) | [SqlSelectGrammarTests.cs](tests/GrammarAi.Tests/SqlSelectGrammarTests.cs) |
| Observer condition and gate-intent schema | [ObserverGrammarDefinition.cs](ObserverGrammarDefinition.cs) | [ObserverGrammarTests.cs](tests/GrammarAi.Tests/ObserverGrammarTests.cs) · [Observer grammar guide](docs/OBSERVER_GRAMMAR.md) |

The [Domain Completeness Audit](docs/DOMAIN_COMPLETENESS.md) is the authoritative scope ledger: it records what each resource models, what it omits, and which responsibilities remain with ProtocolAi, the host, or optional future adapters. The [Typed Structural Schema](docs/STRUCTURAL_SCHEMA.md) defines the proposal wire shape and compatibility behavior. Test presence does not imply full language conformance; consult each resource's limitations before treating it as a general-purpose grammar.

## AI agent onboarding

Before changing this repository, read [AGENTS.md](AGENTS.md) and the [shared FSM_COS Documentation Standard](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/DOCUMENTATION_STANDARD.md).

## Where it fits

- [ProtocolAi](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi) owns vocabulary/category and member-symbol identities.
- [CommandAi](https://github.com/TrentBest/TheSingularityWorkshop.CommandAi) owns command proposal representations and may carry an optional opaque GrammarAi body in its enriched form; it does not validate that body.
- [HeadlessAi](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi) provides configured AI endpoint communication.
- [FSM_COS](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS) composes reusable MicroBundle capabilities into a runtime assembly.
- [SingularityBot](https://github.com/TrentBest/TheSingularityWorkshop.SingularityBot) is currently a CommandAi consumer; GrammarAi remains an optional authoring/interchange candidate, not a bot runtime dependency.

GrammarAi does not call a model, parse arbitrary generated text, authorize actions, or execute commands. The host binds external references to the exact request/catalog snapshot, supplies domain meaning, applies policy, and decides what happens.

**Explore the Workshop:** [Find packages on NuGet](https://www.nuget.org/packages?q=TheSingularityWorkshop) · [Browse the repository guide](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/WORKSHOP_REPOSITORIES.md).

---

<p align="center"><a href="https://github.com/TrentBest">GitHub</a> · <a href="https://coderlegion.com/">Coder Legion</a> · <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a></p>

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
