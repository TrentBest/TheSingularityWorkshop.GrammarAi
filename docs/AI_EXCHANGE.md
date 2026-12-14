<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# GrammarAI AI Exchange

> **Status: partial implementation plus architectural design note.** GrammarAi implements a deterministic structural proposal codec (GrammarStructureProposalCodec) for validated typed graph instances. It does not call an LLM, provide a provider adapter, parse arbitrary model text, or validate arbitrary responses against the full production grammar. The end-to-end exchange pipeline below remains host integration direction, not a shipped provider/exchange API.

## Grammar is the shape the model is allowed to speak

ProtocolAI defines **WHAT** the application knows.

GrammarAI defines **HOW** those identities may be composed.

An AI exchange needs both.

```text
ProtocolAI
    |
    | vocabulary / meaning
    v
GrammarAI
    |
    | legal structure
    v
AI Exchange
    |
    v
LLM / human interaction
```

![GrammarAI AI Exchange boundary — design illustration, not a shipped exchange API](images/ai-exchange-stack.svg)

The image is retained from the exchange-foundation work and now explicitly labels the provider/host exchange as design direction. GrammarAI can participate in a host-managed exchange without becoming an LLM client; this repository does not currently implement that exchange orchestration.

---

## The exchange has two paths

A future host integration could use the same GrammarAI definition for:

- a copy/paste interaction with a human-facing LLM;
- a connected provider adapter.

```text
                         GrammarAI
                            |
                    structured definition
                            |
                +-----------+-----------+
                |                       |
                v                       v
          COPY / PASTE             PROVIDER ADAPTER
                |                       |
                +-----------+-----------+
                            |
                            v
                           LLM
                            |
                            v
                    model response
                            |
                +-----------+-----------+
                |                       |
                v                       v
             pasted                 connected
             response               response
                |                       |
                +-----------+-----------+
                            |
                            v
                    host validation
```

Transport does not change grammar semantics.

---

## What the model receives

A useful model-facing exchange can expose:

1. the ProtocolAI vocabulary;
2. the GrammarAI definition;
3. selected runtime context;
4. the current request;
5. explicit response expectations.

For example:

```text
PROTOCOL
[1001] People
  [2001] bobId = "Bob"
  [2002] janeId = "Jane"

GRAMMAR
[3001] Greeting start=[4001]
  rule [5001] [4001] -> [1001:2001]
  rule [5002] [4001] -> [1001:2002]

CONTEXT
selectedPerson = [1001:2001]

REQUEST
Generate a greeting for the selected person.
```

The exact envelope syntax is a host concern until the exchange contract is finalized.

The important property is that the model receives **meaning and legal structure separately**.

---

## Grammar is a constraint description, not an execution engine

GrammarAI can describe legal structure.

It should not:

- call a provider;
- store an API key;
- send HTTP;
- select a model;
- execute a command;
- mutate application state.

A future adapter may translate GrammarAI into:

- a provider grammar;
- a JSON Schema;
- a constrained-output representation;
- a local parser;
- another execution-specific structural format.

That translation belongs at the boundary.

```text
GrammarAI
    |
    v
provider-neutral structure
    |
    +--> Provider A format
    +--> Provider B format
    +--> local parser
    +--> clipboard instructions
```

This keeps the grammar portable.

---

## Design direction: human-readable and machine-readable forms

The Workshop may eventually maintain two manifestations of the same grammar. Today, GrammarDefinition.Describe() provides deterministic diagnostic text, while GrammarStructureProposalCodec serializes typed structural graph proposals as bounded JSON using the single current tagged proposal format (marker 1); unpublished untagged development tuples are not read. A complete serializer for grammar-definition manifests, provider-format adapter, and exchange orchestrator are not implemented in this package.

### Human-readable

Optimized for:

- copy/paste;
- debugging;
- documentation;
- inspection;
- teaching.

### Machine-readable

Optimized for:

- validation;
- transport;
- serialization;
- provider adapters;
- FSM_COS composition.

They must describe the same semantic object.

```text
             GrammarDefinition
                    |
          +---------+---------+
          |                   |
          v                   v
     human form          machine form
          |                   |
          +---------+---------+
                    |
                    v
              same semantics
```

---

## Intended response-validation pipeline (not implemented by GrammarAi)

The host should never treat arbitrary model text as an already-valid grammar instance.

The intended pipeline is:

```text
LLM response
     |
     v
transport decode
     |
     v
grammar validation
     |
  +--+--+
  |     |
valid  invalid
  |     |
  v     v
ProtocolAI    clarification /
resolution    rejection
  |
  v
host policy
```

The current GrammarAi package validates grammar-definition invariants and typed structural graph instances. GrammarStructureProposalCodec.Deserialize validates the single current tagged structural proposal format (marker 1) against a caller-selected definition and, for external category values, a host-supplied resolver. It does not parse arbitrary model text, validate arbitrary responses against the production grammar, or establish semantic correctness; those remain host-side responsibilities.

ProtocolAI establishes what referenced identities mean.

The host decides what the result is allowed to do.

---

## Contextual interaction

A contextual session should be able to retain a stable semantic frame rather than repeatedly rebuilding it from natural-language prose.

Conceptually:

```text
SESSION
  |
  +-- Protocol definitions
  +-- Grammar definitions
  +-- selected context
  +-- prior accepted exchanges
  +-- current request
  |
  v
provider / clipboard
  |
  v
response
  |
  v
validated semantic result
```

This is one place where the phrase **interaction at speed** becomes technically meaningful: the host can maintain a stable context and send only the delta that changes between interactions.

That is an architectural direction, not yet an implementation guarantee.

---

## API keys stay above GrammarAI

Credentials belong to the host/provider boundary.

```text
GUI / host
   |
   +-- provider
   +-- model
   +-- endpoint
   +-- credential
   |
   v
provider adapter
   |
   v
GrammarAI translation
   |
   v
LLM
```

GrammarAI should never receive or retain an API key.

A provider adapter can be swapped without changing the grammar definition.

---

## Future composition

The intended Workshop progression is:

```text
ProtocolAI
   WHAT
     |
     v
GrammarAI
   HOW
     |
     v
AI Exchange
   WHAT + HOW + CONTEXT + REQUEST
     |
     v
provider adapter OR clipboard
     |
     v
LLM
     |
     v
validated result
     |
     v
FSM_COS / host
```

GrammarAI's role is therefore stable even as the transport changes.



---

## FSM_Execution owns workflow lifecycle

Within the Workshop runtime, **FSM_Execution owns workflow execution and lifecycle**. GrammarAi is a reusable structural capability that an FSM_Execution-registered handler may call when it needs to validate a grammar definition or a bounded structural proposal.

The ownership boundary is deliberately one-way:

```text
ProtocolAi events / identities
             |
             v
FSM_Execution
  workflow lifecycle, routing,
  replay, scheduling, persistence
             |
             v
FSM_Execution-registered handler
             |
             +----> GrammarAi
             |      grammar structure and
             |      deterministic structural validation
             |
             v
Host policy
  authorization, approval, execution
```

GrammarAi does not register or own workflows, subscribe to events, schedule work, maintain workflow state, replay or retry deliveries, persist gates, dispatch commands, or execute handlers. It has no dependency on FSM_Execution or GUI. GUI is optional presentation chosen by the host; it is not part of the grammar capability.

A handler may use GrammarAi as a library, but the workflow remains an FSM_Execution concern from admission through completion. Structural validity is only an input to the host's independent evidence, policy, authorization, and execution decisions.

---

## Command proposals sit above grammar

GrammarAi defines **HOW protocol identities may legally compose**. It does not decide what an application should execute.

A host may use a grammar to describe the structure of a proposed command, then represent that proposal with CommandAi. These are separate artifacts with separate responsibilities:

```text
ProtocolAi
  WHAT identities mean
       |
       v
GrammarAi
  HOW identities may be organized
       |
       v
CommandAi
  VERSIONED PROPOSAL representation
       |
       v
Host application
  resolve -> validate -> authorize -> approve -> execute
```

For example, a grammar might describe the legal structure of an action selection and its target. CommandAi can carry a versioned proposal using opaque action and parameter identities plus explicitly typed values. Neither a valid grammar definition nor a well-formed command proposal proves user intent, policy compliance, or permission.

The host remains responsible for linking protocol references, validating candidate output against the intended grammar, resolving command identities, checking current application state, applying authorization and approval policy, and dispatching any permitted operation.

The important boundary is:

- **ProtocolAi** owns vocabulary and symbol identity.
- **GrammarAi** owns structural composition.
- **CommandAi** owns versioned command-proposal representation; it does not execute.
- **HeadlessAi** owns configured endpoint request/response communication.
- **The host** owns interpretation, trust, policy, authorization, approval, and execution.

GrammarAi remains free of execution, providers, GUI frameworks, and API credentials.

## Related implementation references

- [GrammarAi Gallery](GALLERY.md)
- [Consuming GrammarAi](CONSUMING.md)
- [Examples](EXAMPLES.md)
- [Grammar definition tests](../tests/GrammarAi.Tests/GrammarDefinitionTests.cs)
- [Typed structural instance and proposal codec tests](../tests/GrammarAi.Tests/GrammarStructureInstanceTests.cs)
- [Typed structural schema and current tagged proposal contract](STRUCTURAL_SCHEMA.md)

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

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
