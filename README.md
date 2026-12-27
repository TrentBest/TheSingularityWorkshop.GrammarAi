<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>


# TheSingularityWorkshop.GrammarAi

[![GrammarAi Pages](https://img.shields.io/website?url=https%3A%2F%2Ftrentbest.github.io%2FTheSingularityWorkshop.GrammarAi%2F&label=Pages&style=flat-square)](https://trentbest.github.io/TheSingularityWorkshop.GrammarAi/)
[![Pages workflow](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.GrammarAi/pages.yml?branch=development&style=flat-square&label=Pages%20build)](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/workflows/pages.yml)

**Language Foundry — Workshop-native immersive experience in development.** The earlier [Pages artifact build #49146559327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559327) is a historical interaction prototype only: it uses a rejected third-party Three.js adapter and is **not eligible for deployment or production acceptance**. The replacement is being coordinated through the Workshop-owned Renderer → Visualize path; StoryBuilder's authored scene/beat contract is now the upstream narrative input. See the [experience contract](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/site/EXPERIENCE.md) for exact ownership, evidence, and current blockers.

[![Build](https://img.shields.io/github/actions/workflow/status/TrentBest/TheSingularityWorkshop.GrammarAi/build.yml?branch=development&style=flat-square&logo=github)](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/workflows/build.yml)
[![NuGet version](https://img.shields.io/nuget/v/TheSingularityWorkshop.GrammarAi?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.GrammarAi)
[![NuGet downloads](https://img.shields.io/nuget/dt/TheSingularityWorkshop.GrammarAi?style=flat-square&logo=nuget&logoColor=white)](https://www.nuget.org/packages/TheSingularityWorkshop.GrammarAi)
[![Code Coverage](https://img.shields.io/codecov/c/github/TrentBest/TheSingularityWorkshop.GrammarAi?style=flat-square)](https://codecov.io/gh/TrentBest/TheSingularityWorkshop.GrammarAi)
[![Sith Policy](assets/sith-policy.svg)](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/workflows/sith-policy.yml)
[![Last commit](https://img.shields.io/github/last-commit/TrentBest/TheSingularityWorkshop.GrammarAi?style=flat-square)](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commits/development)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](https://opensource.org/licenses/MIT)






> **The structure layer for self-defining, integer-backed AI protocols.**

ProtocolAI gives application-owned identities an address; GrammarAI defines how those addresses can be connected through a grammar.

```mermaid
flowchart TD
  P[ProtocolAI identities] --> T[Grammar terminals]
  T --> G[Grammar rules]
  G --> V[Structured language]
  V --> H[Host-owned interpretation]
```

## 🟦 01 — What

GrammarAI is a structural .NET library with two complementary models: an integer-backed production grammar, and a typed knowledge-map model built from versioned node kinds, contextual slots, and bounded graph relationships. Both can reference externally owned ProtocolAI identities. GrammarAI validates structure without taking ownership of vocabulary meaning, host context, domain semantics, or execution.

## 🟣 02 — Why

Identity and structure are different concerns. GrammarAI lets independent protocols express valid relationships between symbols without copying their identities, choosing a model provider, or deciding what a host should execute.

**Explore the Workshop:** [Find packages on NuGet](https://www.nuget.org/packages?q=TheSingularityWorkshop) · [Browse the repository guide](https://github.com/TrentBest/TheSingularityWorkshop.FSM_COS/blob/development/docs/WORKSHOP_REPOSITORIES.md)

## 🔺 03 How

Define terminals and nonterminals, compose grammar rules, and validate structure without letting the grammar own identity, the model, or execution.

## 🟢 04 See it in a minute

![Animated walkthrough of a GrammarAI definition: start symbol, alternative productions, ordered sequences, and the structural-validation boundary](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GrammarAi/development/docs/images/grammar-derivation.svg)

The picture teaches the core distinction: **different rules offer alternatives; symbols inside one rule are an ordered sequence.** Building the grammar checks its internal structure, but external protocol references still need to be resolved by the host, and no grammar check authorizes an action. Use `FindUnresolvedProtocolReferences` with a host-owned lookup to list missing protocol/symbol pairs in first-use order, without adding a ProtocolAi dependency.

Start with the [visual tour](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/GALLERY.md), then follow the quick-start below. For the typed graph API, read the [Typed Structural Schema](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/STRUCTURAL_SCHEMA.md) and [Knowledge Mapping Model](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/KNOWLEDGE_MAPPING_MODEL.md). For the bot-specific boundary, see [GrammarAi and SingularityBot](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/INTEGRATION_SINGULARITYBOT.md). Grammar describes structure; it does not execute commands.

## 🟪 05 Documentation and theory

[Problem domain](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/PROBLEM_DOMAIN.md) — grammar concepts, structural validation, and non-goals.

[Documentation index](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/DOCUMENTATION_INDEX.md) · [Language Foundry experience contract](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/site/EXPERIENCE.md) · [renderer-neutral exhibit catalog](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/LANGUAGE_FOUNDRY_EXHIBIT_CATALOG.md) · [Gallery](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/GALLERY.md) · [If you only have a minute](#if-you-only-have-a-minute) · [Build a grammar](#6-build-a-grammar) · [Consuming guide](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md)

---

## Detailed guide

**The structure layer for self-defining, integer-backed AI protocols.**

<p align="center">
  <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.GrammarAi/development/docs/images/grammar-ai-money-shot.svg" alt="GrammarAI architecture: ProtocolAI identities become structured through GrammarAI" width="1100">
</p>

<p align="center"><strong>ProtocolAI gives meaning an address. GrammarAI gives those addresses a language.</strong></p>

> **GrammarAI defines how application-owned identities may be connected without owning the identities or the model that eventually consumes them.**

---

## If you only have a minute

GrammarAI answers:

> **How can these things be connected?**

ProtocolAI answers:

> **What is this thing?**

Together:

```text
ProtocolAI                         GrammarAI
WHAT                               HOW
identity                           structure
vocabulary                         productions
owned symbols                      relationships
     |                                  |
     +------------ references ----------+
                      |
                      v
             abstract AI structure
                      |
                      v
                 host / adapter
```

The smallest useful GrammarAI program is:

```csharp
using TheSingularityWorkshop.GrammarAi;

var grammar = new GrammarBuilder(
        3001,
        "Greeting",
        4001)
    .Rule(
        5001,
        4001,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2001)))
    .Rule(
        5002,
        4001,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2002)))
    .Build();

Console.WriteLine(grammar.Describe());
```

It produces a self-description such as:

```text
[3001] Greeting start=[4001]
  rule [5001] [4001] -> [1001:2001]
  rule [5002] [4001] -> [1001:2002]
```

**That is the core idea. The rest of this document progressively explains the boundary, the API, the architecture, and the current limits.**

### Go directly to the depth you need

| I want to... | Read |
|---|---|
| Install and use GrammarAI | [Consuming GrammarAI](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md) |
| See concrete patterns | [Examples](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md) |
| Understand why the boundary exists | [Theory](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md) |
| See the concepts visually | [Gallery](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/GALLERY.md) |

---

# 1. What GrammarAI actually does

GrammarAI is a deliberately small structural layer.

It gives an application two complementary structural representations.

**Production grammar:**
- a grammar identity and start symbol;
- integer-backed nonterminals and ordered production rules;
- references to externally owned protocol symbols;
- deterministic structural validation and self-description.

**Typed knowledge map:**
- versioned grammar-owned node kinds and contextual slots;
- typed relationships to nested nodes or external ProtocolAi category/member identities;
- required, optional, repeated, and bounded cardinality;
- immutable graph instances and a compact, versioned proposal codec;
- host-supplied external-reference resolution against the exact request snapshot.

The production grammar and typed graph model solve related but distinct representation problems. See the [Typed Structural Schema](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/STRUCTURAL_SCHEMA.md) and [Knowledge Mapping Model](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/KNOWLEDGE_MAPPING_MODEL.md).

The same structural foundation now has bounded domain resources: five independently composable C# syntax slices, RFC 8259 JSON, RFC 3986 URI-reference, XML 1.0 document structure, RFC 9110 §§5.1/5.5 HTTP field-line ABNF, a 45-production dialect-neutral SQL SELECT core, and the separate Observer condition/gate-intent schema. These are structural definitions over host-owned token identities—not source parsers, complete language implementations, semantic validators, or execution engines. The [Domain Completeness Audit](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/DOMAIN_COMPLETENESS.md) records each resource's exact boundary.

```text
application meaning
        |
        v
   ProtocolAI
      WHAT
        |
        v
   GrammarAI
       HOW
        |
        v
 host / adapter
        |
        v
 model / system
```

**GrammarAI stops at the structural boundary.**

Deeper: [Theory — The deterministic boundary](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md#the-deterministic-boundary-after-the-model).

---

# 2. What GrammarAI does not do

This boundary is just as important.

GrammarAI does **not** own:

- an LLM client;
- model selection;
- inference;
- tokenization;
- prompt transport;
- a universal protocol vocabulary;
- REST/OpenAPI;
- GUI rendering;
- MicroBundle hosting;
- tool execution;
- application workflows;
- provider-specific grammar formats.

So this is intentional:

```text
GrammarAI
    |
    +--> "Here is the structure."
```

This is not:

```text
GrammarAI
    |
    +--> call a model
    +--> execute a tool
    +--> render a GUI
    +--> run an application
```

Those concerns belong downstream.

For consumer boundaries, see [Consuming GrammarAI](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md).

---

# 3. WHAT → HOW

A vocabulary and a grammar solve different problems.

Suppose an application owns:

```text
[1001] People

[2001] Bob
[2002] Jane
```

That tells us what the symbols mean.

It does not tell us how they may participate in a structure.

GrammarAI can describe:

```text
[4001] -> [1001:2001]
[4001] -> [1001:2002]
```

Now there is a relationship.

**The grammar owns the relationship. The protocol owns the meaning.**

```text
ProtocolAI
   |
   | WHAT
   | [1001:2001] = Bob
   |
   v
GrammarAI
   |
   | HOW
   | [4001] -> [1001:2001]
   |
   v
structured representation
```

Deeper: [Theory — From vocabulary to language](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md#from-vocabulary-to-language).

---

# 4. Ownership: reference, don't copy

GrammarAI represents an external terminal as:

```text
[protocolId:symbolId]
```

For example:

```text
[1001:2001]
```

means:

```text
protocol = 1001
symbol   = 2001
```

GrammarAI can therefore say:

> This grammar position references symbol 2001 from protocol 1001.

It does **not** say:

> GrammarAI owns symbol 2001.

That keeps the structural layer from becoming a second vocabulary system.

```text
ProtocolAI
    |
    +-- owns [1001:2001]
    +-- owns [1001:2002]

GrammarAI
    |
    +-- owns [4001]
    +-- owns production [5001]
    +-- references [1001:2001]
    +-- references [1001:2002]
```

Deeper: [Consuming GrammarAI — Protocol identities](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md#2-start-with-protocol-identities).

---

# 5. The two fundamental symbol types

## Nonterminal

A nonterminal belongs to the grammar:

```csharp
var greeting = GrammarSymbol.NonTerminal(4001);
```

A referenced nonterminal must have a production rule.

## Protocol terminal

A protocol terminal belongs to an external vocabulary:

```csharp
var bob = GrammarSymbol.Terminal(
    new GrammarProtocolReference(1001, 2001));
```

So:

```text
[4001]
  |
  +--> [1001:2001]
```

means the grammar references an external protocol identity; it does not redefine it.

Deeper: [Examples — One protocol symbol](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md#example-1--one-protocol-symbol).

---

# 6. Build a grammar

A grammar currently has three central pieces:

1. its identity;
2. its start symbol;
3. its production rules.

```csharp
var grammar = new GrammarBuilder(
        3001,
        "Greeting",
        4001)
    .Rule(
        5001,
        4001,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2001)))
    .Rule(
        5002,
        4001,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2002)))
    .Build();
```

Conceptually:

```text
[3001] Greeting
    |
    +-- start = [4001]
             |
             +-- rule [5001] -> [1001:2001]
             +-- rule [5002] -> [1001:2002]
```

The builder creates the structural artifact.

It does not turn that artifact into an execution engine.

Deeper: [Consuming GrammarAI — Define a grammar](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md#3-define-a-grammar).

---

# 7. Grammars can be nested

A grammar can reference another nonterminal:

```csharp
var grammar = new GrammarBuilder(
        3001,
        "Greeting",
        4001)
    .Rule(
        5001,
        4001,
        GrammarSymbol.NonTerminal(4002))
    .Rule(
        5002,
        4002,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2001)))
    .Build();
```

That produces:

```text
[4001]
   |
   v
[4002]
   |
   v
[1001:2001]
```

This is structural composition, not an execution instruction.

Deeper: [Examples — Nested structure](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md#example-3--nested-structure).

---

# 8. A grammar describes itself

The grammar exposes a deterministic description:

```csharp
Console.WriteLine(grammar.Describe());
```

For example:

```text
[3001] Greeting start=[4001]
  rule [5001] [4001] -> [1001:2001]
  rule [5002] [4001] -> [1001:2002]
```

That makes the grammar inspectable as data.

A self-describing structure can eventually be:

- diagnosed;
- documented;
- tested;
- serialized;
- compared;
- versioned;
- visualized;
- translated;
- composed.

Those capabilities do not need to be forced into the current core.

Deeper: [Theory — The grammar as a self-describing artifact](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md#the-grammar-as-a-self-describing-artifact).

---

# 9. Why integer-backed?

The integer is an address, not the meaning.

```text
[3001] Greeting
start = [4001]
rule  = [5001]
terminal = [1001:2001]
```

That makes identity explicit and transportable.

The same identity can survive later operations such as:

- serialization;
- composition;
- inspection;
- comparison;
- storage;
- versioning;
- translation between hosts.

The owning system supplies the meaning.

GrammarAI supplies the structural address and relationship.

---

# 10. Why this matters for AI

An AI-facing structure eventually crosses a boundary.

The model may be probabilistic.

The application may need deterministic structure.

So the architecture can separate:

```text
probabilistic language
        |
        v
owned identity
   ProtocolAI
        |
        v
owned structure
   GrammarAI
        |
        v
host translation
        |
        v
validated / constrained representation
        |
        v
execution
```

GrammarAI is not claiming to solve every step.

It provides the structural artifact that later steps can consume.

Deeper: [Theory — Provider neutrality](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md#provider-neutrality).

---

# 11. Provider neutrality

The grammar should not contain:

```text
if OpenAI ...
if Anthropic ...
if Gemini ...
```

That would make GrammarAI a provider integration layer.

Instead:

```text
                     GrammarAI
                         |
                  abstract grammar
                         |
             +-----------+-----------+
             |           |           |
             v           v           v
        provider A  provider B   validator
          adapter      adapter      adapter
             |           |           |
             +-----------+-----------+
                         |
                         v
                        host
```

The provider-specific representation belongs downstream.



---

# 12. Grammar is not execution

This distinction is fundamental.

A rule such as:

```text
[4001] -> [1001:2001]
```

does **not** mean:

> Execute Bob.

It means:

> This structural position may resolve to the symbol owned by protocol 1001 with symbol identity 2001.

The grammar describes a legal structural relationship.

A host decides what that relationship means operationally.

That prevents GrammarAI from quietly becoming a workflow engine.

Deeper: [Theory — Grammar is not execution](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md#grammar-is-not-execution).

---

# 13. Independent protocols can meet at the grammar

Imagine:

```text
Protocol A
[7100] Commands
[7101] move

Protocol B
[7200] Objects
[7201] forge
```

A grammar can reference both.

The grammar becomes the structural meeting point while neither protocol loses ownership of its vocabulary.

The current alpha deliberately stops before assigning execution semantics to that combination.

Deeper: [Examples — Combining independent protocols](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md#example-4--combining-independent-protocols).

---

# 14. The Workshop stack

Within The Singularity Workshop:

```text
                    DOMAIN
                       |
                       v
                  ProtocolAI
                     WHAT
                       |
                       v
                  GrammarAI
                      HOW
                       |
                       v
              provider / host adapter
                       |
                       v
                     model
                       |
                       v
                 host validation
                       |
                       v
                    execution
```

The principle is simple:

> A foundation should know the shape of its capability without becoming coupled to every environment that may use it.

GrammarAI provides structure.

The host provides environment and execution.

A future composition layer can assemble those capabilities.

---

# 15. Deprobabilization in one sentence

**ProtocolAI reduces semantic ambiguity; GrammarAI reduces structural ambiguity.**

Neither package makes an LLM deterministic. Together they give a host explicit artifacts against which model output can be resolved and validated before execution.

See **[GrammarAI Theory](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md)** for the deeper argument and its limits.

---

# 16. Current alpha boundary

**Current source candidate: `0.1.0-alpha.3` targeting .NET 10 (`net10.0`).** The currently published `0.1.0-alpha.2` package predates this target-framework standardization; it remains installable on .NET 10, but new source builds and the next package candidate target .NET 10 only.

The current source candidate establishes two structural surfaces:

- production grammar identity, start symbols, nonterminals, ordered productions, external protocol references, self-description, and structural validation;
- typed node/slot definitions, versioned structural schemas, immutable graph instances, typed nested/external relationships, cardinality and ordering checks, snapshot-bound external-reference resolution, and compact proposal serialization/deserialization.

The current QuickStart exercises both surfaces, including bounded C# expression/type/declaration grammar resources and a conditional-control-flow graph. These are bounded structural resources, not a complete C# language definition or compiler.

It does **not** establish:

- grammar parsing;
- grammar compilation;
- provider-specific grammar export;
- constrained decoding;
- protocol negotiation;
- grammar version negotiation;
- execution semantics;
- a model client;
- a runtime workflow engine.

Those are future composition questions.



---

# 17. What happens when you consume it?

The intended flow is:

```text
1. Obtain or define protocol identities
                |
                v
2. Reference those identities
                |
                v
3. Define grammar nonterminals
                |
                v
4. Add production rules
                |
                v
5. Build the grammar
                |
                v
6. Inspect / validate
                |
                v
7. Give the artifact to a host or adapter
```

For production grammars, the steps above build and inspect ordered productions. For typed knowledge maps, the host instead selects a versioned `GrammarStructureDefinition`, supplies a snapshot-bound external-reference resolver when needed, and validates a `GrammarStructureInstance` or proposal through `GrammarStructureProposalCodec`.

The final interpretation, semantic/domain checks, policy, authorization, and execution deliberately belong outside the core. See the [consuming guide](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md) for both paths.

---

# 18. Install and use

The following package command installs the **historical published `0.1.0-alpha.2`** release. It predates the current .NET 10 source standardization and does not contain every API on `development`. It remains available for consumers that intentionally target that older package contract; it is not the current source candidate.

The current source candidate is `0.1.0-alpha.3`, targeting **.NET 10 (`net10.0`)**, and has not been published. To use the current implementation, build and reference the project from this repository rather than assuming the older NuGet package has the same API.

```bash
dotnet add package TheSingularityWorkshop.GrammarAi --version 0.1.0-alpha.2
```

Or:

```xml
<PackageReference Include="TheSingularityWorkshop.GrammarAi" Version="0.1.0-alpha.2" />
```

Then:

```csharp
using TheSingularityWorkshop.GrammarAi;

var grammar = new GrammarBuilder(
        3001,
        "Greeting",
        4001)
    .Rule(
        5001,
        4001,
        GrammarSymbol.Terminal(
            new GrammarProtocolReference(1001, 2001)))
    .Build();

Console.WriteLine(grammar.Describe());
```

For the complete practical guide: [Consuming GrammarAI](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md).

For runnable patterns: [Examples](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md).

---

# 19. Try the repository example

The repository contains an executable quickstart:

```bash
dotnet run --project examples/GrammarAi.QuickStart/GrammarAi.QuickStart.csproj
```

The example intentionally stays small.

The goal is to make the structural boundary obvious before adding infrastructure.

---

# 20. Development

```bash
dotnet restore TheSingularityWorkshop.GrammarAi.slnx
dotnet build TheSingularityWorkshop.GrammarAi.slnx --configuration Release
dotnet test TheSingularityWorkshop.GrammarAi.slnx --configuration Release
dotnet pack TheSingularityWorkshop.GrammarAi.csproj --configuration Release --output ./artifacts
```

The public workflow restores, builds, tests with coverage, packs the NuGet artifact, verifies packaged documentation and a clean consumer install, then uploads build artifacts. The NuGet publication job remains disabled until the repository owner explicitly authorizes a release.

---

# 21. Documentation map

- **Want to use GrammarAi?** Start with the [Consuming Guide](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md) for installation, grammar definition, validation, and inspection.

The README is the **map**.

The linked documents are the **rooms**.

| Need | Go here |
|---|---|
| Install, define, and validate | [CONSUMING.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md) |
| Knowledge-mapping architecture | [KNOWLEDGE_MAPPING_MODEL.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/KNOWLEDGE_MAPPING_MODEL.md) |
| Typed structural schemas and proposal codec | [STRUCTURAL_SCHEMA.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/STRUCTURAL_SCHEMA.md) |
| Observer conditions and gate-intent structure | [OBSERVER_GRAMMAR.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/OBSERVER_GRAMMAR.md) |
| ProtocolAi / consumer boundaries | [ECOSYSTEM_ADOPTION_AUDIT.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/ECOSYSTEM_ADOPTION_AUDIT.md) |
| SingularityBot integration boundary | [INTEGRATION_SINGULARITYBOT.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/INTEGRATION_SINGULARITYBOT.md) |
| Runnable patterns | [EXAMPLES.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md) |
| Theory and design rationale | [THEORY.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md) |
| Gallery and evidence links | [GALLERY.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/GALLERY.md) |
| ABNF expression model and RFC 5234 / RFC 7405 boundary | [ABNF_REPRESENTATION_BOUNDARY.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/ABNF_REPRESENTATION_BOUNDARY.md) |
| Release readiness | [RELEASE_READINESS.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/RELEASE_READINESS.md) |
| Package | [NuGet](https://www.nuget.org/packages/TheSingularityWorkshop.GrammarAi) |
| Source | [GitHub](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi) |

The README answers **what is this?**

The linked documents answer **how does it work?**

The source answers **exactly how is it implemented?**

That gives a reader a high-level path without throwing away the detail needed by someone who wants to understand the machinery.

---

# 22. Architectural invariant

> **GrammarAI describes how protocol symbols may be connected without owning the symbols' meaning or the model that consumes the structure.**

In one line:

```text
ProtocolAI = WHAT
GrammarAI  = HOW
Host       = EXECUTION
```

That is the boundary.

Everything else composes around it rather than blurring it.

---

## Resources

- **NuGet:** https://www.nuget.org/packages/TheSingularityWorkshop.GrammarAi
- **Source:** https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi
- **Theory:** [docs/THEORY.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/THEORY.md)
- **Examples:** [docs/EXAMPLES.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/EXAMPLES.md)
- **Consuming:** [docs/CONSUMING.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/CONSUMING.md)
- **Observer grammar:** [docs/OBSERVER_GRAMMAR.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/OBSERVER_GRAMMAR.md) — bounded observer conditions and gate-transition intent; no evidence evaluation or execution.
- **AI Exchange design:** [docs/AI_EXCHANGE.md](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/blob/development/docs/AI_EXCHANGE.md) — host/LLM exchange architecture and ownership boundaries; design guidance, not a shipped exchange API.

- **ProtocolAI:** https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi
- **Verified host example:** [AnyApp WorkshopSemanticExchange.cs](https://github.com/TrentBest/AnyApp/blob/master/WorkshopSemanticExchange.cs)
- **Host tests:** [AnyAppRuntimeTests.cs](https://github.com/TrentBest/AnyApp/blob/master/tests/TheSingularityWorkshop.AnyApp.Tests/AnyAppRuntimeTests.cs)
- **Cross-repository usage map:** [ProtocolAi Across the Workshop](https://github.com/TrentBest/TheSingularityWorkshop.ProtocolAi/blob/development/docs/ECOSYSTEM_USAGE_MAP.md)
- **FSM_API:** https://www.nuget.org/packages/TheSingularityWorkshop.FSM_API
- **MicroBundleDomain:** https://github.com/TrentBest/TheSingularityWorkshop.MicroBundleDomain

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
