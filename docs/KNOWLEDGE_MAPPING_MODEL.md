<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# GrammarAi — Knowledge Mapping Model

## 1. Purpose: represent meaning and structure, not compile source

GrammarAi is an AI-facing knowledge-mapping layer. It is not intended to become a compiler, compiler front end, or general-purpose source-code execution engine.

The goal is to let an AI refer to known concepts and their permitted relationships using stable integer identities and compact structures. Human-readable names and descriptions help define and inspect the map; they are not required to be repeated in every model exchange.

| Layer | Owns | Does not own |
|---|---|---|
| ProtocolAi | Vocabulary identity: protocol IDs, symbol IDs, names, values, and globally shared vocabulary metadata when defined | Grammar productions or application execution |
| GrammarAi | Grammar-owned node kinds, contextual roles/slots, nonterminals, productions, ordering, composition, structural validation, and opaque qualified references to external categories/members | Global vocabulary identity/category metadata, host catalog membership/exposure, or authorization |
| Host/application | Registry, context, prompt construction, identifier lifecycle, validation policy, and interpretation | The reusable grammar definition itself |
| LLM | Selects and composes mapped structures; proposes new identifiers when permitted | Authority to execute a proposal |

## 2. Token identity versus grammatical role

A source-language spelling such as the C# keyword if is not the structure. It is one representation of a known vocabulary item.

A ProtocolAi symbol can provide a stable identity for that item. GrammarAi then defines the role that identity can occupy and the relationships in which it participates.

ProtocolAi owns the stable identity of vocabulary categories/protocols and their member symbols. GrammarAi does not infer or duplicate that metadata. A GrammarAi structural slot may target one opaque external category identity, and each external relationship carries a qualified pair: category/protocol ID plus member symbol ID. The host-supplied resolver checks that pair against the exact catalog/capability snapshot used for the request.

A category identity and a grammatical role are different dimensions. The category identifies the namespace in which a vocabulary member is defined; the GrammarAi slot identifies the contextual role the value plays in one structure (for example, Condition, Body, Repository, or Trigger). The same member number may appear under two category IDs without aliasing. The host decides whether a category/member pair exists and is exposed; GrammarAi checks only the qualified target and graph shape.

## 3. Grammar as a typed relationship map

The existing production model provides grammar-owned nonterminal IDs; ordered production rules; alternative productions for the same left-hand side; ordered symbols within each production; protocol-qualified external terminal references; epsilon and recursive composition.

The typed structural model now adds grammar-owned node-kind IDs, contextual slot IDs, target-kind constraints, cardinality, and ordered graph relationships. A schema can express relationships such as:

- this node is an IfStatement;
- it has one required condition/expression slot;
- it has one required body slot;
- it may have zero or more ordered ElseIfClause children;
- it may have one optional ElseClause;
- the ElseClause has a body but no condition;
- each branch is a distinct node with an explicit role and order.

This is more expressive than merely listing C# punctuation tokens. It maps the conceptual shape of a construct while retaining links to the vocabulary used to express it.

The C# language resources are deliberately split into five independently composable structural grammars. `CSharpExpressionGrammar` (47 productions) describes a bounded precedence and associativity hierarchy, including recursive postfix member access, invocation, and element access, plus implicit-parameter expression-bodied lambdas (`x => e`, `() => e`, `(x, y) => e`) and explicit-type object creation with constructor arguments. `CSharpTypeGrammar` (21 productions) describes qualified names, generic arguments, nullable forms, array ranks, and tuple types. `CSharpDeclarationGrammar` (98 productions) describes methods, properties, fields, constructors, parameters, constructor arguments, indexers, field-like and custom events, unary/binary operator overloads (including checked forms), and implicit/explicit conversion operators; represented property/indexer accessors and operator bodies support the documented block/expression/semicolon forms. `CSharpMetadataGrammar` (40 productions) separately represents attribute sections/targets and generic parameter variance/constraint syntax. `CSharpTypeDeclarationGrammar` (25 productions) composes opaque host-owned attribute, generic-parameter, constraint, base-type, body, and delegate-parameter references into class, struct, interface, record class/struct, and delegate shapes. All five consume host-supplied ProtocolAi identities and keep cross-resource type/expression/block/metadata references opaque rather than duplicating productions. `CSharpGrammarProfile.WorkshopBaseline` declares C# 11 as the target baseline and exposes init-only accessor and checked-operator feature availability; it is explicit metadata, not a production filter or compiler-conformance claim. A pinned test-only Roslyn 4.11.0 corpus checks representative positive/negative examples and selected version boundaries, including metadata forms. That corpus is dialect evidence only: GrammarAi does not parse source, implement a complete C# 11 grammar, bind types, validate declaration-specific placement, prove constraint satisfiability, resolve overloads/conversions, or emit compiler diagnostics. Lexical recognition, semantic legality, and execution remain host/compiler responsibilities.

## 4. Worked example: if / else-if / else

The following illustrates the implemented structural model. The example node and slot IDs are local to this illustrative schema; applications define and version their own maps.

Source-like input:

~~~csharp
if (conditionA)
{
    DoA();
}
else if (conditionB)
{
    DoB();
}
else
{
    DoFallback();
}
~~~

Knowledge-map shape:

~~~text
IfStatement
├── Condition -> Expression(conditionA)
├── Body      -> Block(DoA)
├── ElseIf[0]
│   ├── Condition -> Expression(conditionB)
│   └── Body      -> Block(DoB)
└── Else
    └── Body      -> Block(DoFallback)
~~~

A compact conceptual identity representation might look like:

~~~text
[IfStatement]
  [Condition] -> [ExpressionNode: identifier#A]
  [Body]      -> [BlockNode: invocation#DoA]
  [ElseIf]    -> [ElseIfClause]
                  [Condition] -> [ExpressionNode: identifier#B]
                  [Body]      -> [BlockNode: invocation#DoB]
  [Else]      -> [ElseClause]
                  [Body]      -> [BlockNode: invocation#DoFallback]
~~~

The current proposal contract is implemented by GrammarStructureProposalCodec. It carries the single current format marker, structure-definition ID/version, node tuples, and relationship tuples; see [Typed Structural Schema](STRUCTURAL_SCHEMA.md) for the exact format.

Tagged relationship tuples distinguish nested GrammarAi nodes from external ProtocolAi values. External references are accepted only when a host-supplied IGrammarExternalReferenceResolver.Resolve(GrammarProtocolReference) returns ResolvedAndExposed; UnknownProtocol, UnknownSymbol, and NotExposed are rejected. The host binds that resolver to the exact catalog/capability snapshot used for the model request. The snapshot identifier remains in the host envelope, not in GrammarAi state. The sole current proposal format uses marker 1 and tagged relationships. Earlier untagged development tuples were never published and are not accepted as a legacy format.

The QuickStart demonstrates the bounded expression, type, member-declaration, metadata, and type-declaration resources, then instantiates the complete conditional shape rather than only an if node: one required condition and body, an ordered repeated ElseIf slot, and an optional single Else slot. It serializes and validates that graph, then separately demonstrates host-scoped identifier reuse and a snapshot-bound external ProtocolAi reference. These examples are illustrative host adapters, not a production registry or language-wide C# map.

The important properties are:
- node kinds and slot roles have stable identities;
- relationships are explicit and typed;
- repeated clauses preserve order;
- optional and required relationships are distinguishable;
- variable names are references to host-managed identities, not repeated vocabulary definitions;
- the model can return a compact structure that the host resolves using its current registry.

## 5. C# expression grammar: precedence as reusable structure

The first C# expansion is a bounded production grammar, separate from the control-flow graph schema. `CSharpExpressionGrammar.Create` builds a recursive grammar over host-supplied ProtocolAi token identities. It includes assignment, conditional and null-coalescing expressions, logical OR/AND, bitwise OR/XOR/AND, equality, relational, shifts, additive, multiplicative, unary, identifiers, literals, parenthesized expressions, implicit-parameter expression-bodied lambdas, and explicit-type object creation with host-supplied type references and constructor arguments.

The production layers encode precedence directly: multiplicative expressions nest below additive, shift, relational, equality, bitwise, logical, null-coalescing, conditional, and assignment layers. Binary operator layers use left recursion to express left associativity; assignment and null-coalescing recurse on their right side. Conditional true/false branches recurse through the expression start symbol. Parenthesized expressions also recurse back to that start symbol.

The host passes one category/protocol ID and a complete mapping from `CSharpExpressionToken` roles to ProtocolAi member IDs. GrammarAi validates that every required role has a nonzero identity, but does not own the token catalog, token spelling, language-version selection, or lexical recognition.

This is deliberately a core expression subset, not a complete C# expression grammar. The grammar now includes recursive postfix member access, invocation (with empty or comma-separated argument lists), and element access. The postfix layer binds more tightly than unary operators and can compose chains such as `receiver.Member(arguments)[index]`. Casts, conditional access, lambdas, patterns, query expressions, named/ref/out arguments, and newer language-version features remain future slices. The grammar describes production structure; it does not perform parsing, binding, type checking, overload resolution, or code generation.

The QuickStart prints this grammar alongside the typed If/ElseIf/Else graph. The grammar's production model is the appropriate recursive representation for precedence layers; the typed graph remains useful for explicit contextual roles, cardinality, and ordered relationships.

## 6. New identifiers and conversation context

Not every identifier can be known in advance. A newly introduced variable, method, type, or application-specific name may arrive as text.

The host should own the lifecycle:

1. Receive a model proposal containing a new identifier value.
2. Validate that the proposal is permitted in the current task/context.
3. Allocate or retrieve a stable ProtocolAi identity in the appropriate namespace.
4. Add the mapping to the active context or registry.
5. Include the identity-to-value mapping in subsequent model context as needed.
6. Resolve later references by integer identity rather than repeatedly transmitting the original spelling.

This is context/registry management, not a reason for GrammarAi to own global mutable state. Identity allocation, collision handling, scope, lifetime, and persistence belong to the host or vocabulary owner.

A name's identity should be scoped carefully. Two variables named value in different lexical scopes are not necessarily the same symbol. The mapping contract must distinguish identity from display spelling.

## 7. The AI exchange

The target is not “send the whole C# source to a compiler grammar.” The target is “give the model a compact map of the relevant vocabulary and structural rules, then receive a compact structured proposal.”

A typical exchange has four conceptual parts:

1. Vocabulary manifest: protocol ID, symbol IDs, categories/roles, and only the descriptions needed for the current task.
2. Grammar manifest: grammar identity/version, node/production IDs, slot rules, cardinality, ordering, and allowed alternatives.
3. Context manifest: currently known identifiers and their stable references, scoped to the task.
4. Proposal: integer references and structure, plus literal strings only where a genuinely new value must be introduced.

The host must reject unknown IDs, invalid structure, out-of-scope identifiers, stale versions, and proposals that violate application policy. A structurally valid proposal is not automatically correct, safe, authorized, or executable.

## 8. C# is a vocabulary and structure resource, not a compiler target

A C# mapping can be useful without implementing Roslyn or compiling C#.

The current bounded resources already represent core expressions/operators, a limited implicit-parameter expression-bodied lambda slice, explicit-type object creation, types, member declarations, attribute/generic-constraint metadata syntax, and class/struct/interface/record/delegate declaration shapes. Further C# work should target concrete consumer gaps—such as statements/control-flow beyond the typed conditional graph, object/collection creation, patterns, lambdas, async/await, namespaces, and using directives—rather than imply that the existing five slices are absent. The implemented metadata/type-declaration coverage remains structural syntax only; declaration-specific placement and semantic legality stay with the host/compiler.

The map should be layered. A task that only needs conditional control flow should not need the entire C# language definition in the prompt.

The upstream C# language version and provenance still matter for accuracy. Compiler-grade parsing, binding, type checking, diagnostics, and code generation remain optional host integrations—not the definition of GrammarAi.

## 9. Immediate domain gaps

| Gap | Why it matters | Direction |
|---|---|---|
| External category references | GrammarAi stores qualified opaque category/member IDs; the host resolver validates membership and exposure | Keep global category identity in ProtocolAi and contextual slot role in GrammarAi |
| Cross-repository category metadata | GrammarAi consumes opaque category/member IDs; ProtocolAi remains the identity owner | Coordinate the concrete ProtocolAi category metadata contract; GrammarAi must not duplicate it |
| Typed grammar nodes and slots | Implemented as grammar-owned node kinds and contextual slots | Extend the map with domain-specific structural definitions |
| Optional/repeated relationships | Implemented through slot cardinality and ordered graph relationships | Preserve ordering and constraints in future domain maps |
| Definition and proposal identity | Definition ID/version and the single current proposal marker are implemented | Exact schema matching; one tagged proposal format; no unpublished legacy compatibility path; no implicit schema migration |
| Compact deterministic exchange | Implemented by GrammarStructureProposalCodec | Keep one current encoding while pre-release; add a new compatibility generation only when a published boundary requires coexistence |
| Identifier lifecycle and scope | Example demonstrates host-owned scoped reuse; no production registry service is included | Host owns persistence, collision handling, scope, and context manifest |
| Structural proposal validation | Implemented for identity, slots, cardinality, order, definition version, and resource limits | Add host-specific scope and policy validation outside GrammarAi |
| C# mapping resources | Five independently composable slices are implemented: expression (47), type (21), member declaration (98), metadata (40), and type declaration (25) productions; the C# 11 profile and pinned representative Roslyn 4.11.0 corpus are also implemented | Extend only for concrete consumer needs; keep compiler parsing and semantics outside GrammarAi, and state the bounded coverage explicitly |
| JSON grammar resource | Implemented as a bounded RFC 8259 production grammar (16 rules) over host-supplied ProtocolAi token identities | Lexing, string/number token validation, source parsing, and semantic policy remain host responsibilities; add conformance evidence before claiming full RFC validation |
| URI-reference grammar resource | Implemented as a bounded RFC 3986 URI-reference component grammar (26 productions) | Host owns tokenization and component lexical conformance; not a full RFC validator |
| HTTP field-line ABNF resource | Implemented as a bounded RFC 9110 §§5.1/5.5 generic field-line slice | `HttpFieldSyntaxAbnf`; no byte parser, field-specific semantic validation, or HTTP/1.1 message framing |
| XML document-structure grammar | Implemented as a bounded XML 1.0 document-structure grammar (19 productions) | Host owns matching names, lexical constraints, namespaces, entity/DTD processing, and cross-token well-formedness |
| SQL SELECT grammar | Implemented as a bounded 45-production dialect-neutral SELECT core | `SqlSelectGrammar`; no complete SQL standard/vendor dialect, lexer, semantic analysis, query planning, or execution |
| Cross-request continuity | Later turns must reuse known identities | Host supplies the active mapping/context on each request |

### Definition identity and proposal-format policy

GrammarAi keeps two distinct identity questions separate:

- The definition identity is `(g, gv)`: grammar definition ID plus its consumer-owned structural definition version. A consumer supplies the active `GrammarStructureDefinition`; deserialization rejects a proposal whose grammar ID or definition version differs. A matching numeric ID with a different definition version is stale, not “close enough.”
- The proposal marker (`v`) is the positive format identity carried through CommandAi's opaque-body transport. GrammarAi currently uses marker 1 and tagged relationship tuples: tag 0 carries a nested node instance; tag 1 carries a qualified external ProtocolAi reference.
- The earlier untagged node-only tuple layout existed only during unpublished development. It is not a released compatibility contract, so GrammarAi does not retain a legacy reader or claim a released compatibility migration history.
- While the package remains pre-release, changes to the current proposal format evolve in place and keep the current marker. A new compatibility generation is introduced only after a real published contract creates a boundary where old and new representations must coexist or migrate.
- GrammarAi does not guess, upgrade, downgrade, or transform one definition into another. Consumers pin the intended definition ID/version and reject stale proposals. If a host needs to migrate stored proposals or definitions after a real release boundary, it must implement an explicit adapter with declared source/target identities, bounded inputs, deterministic behavior, and positive/negative contract tests.
- Unsupported markers/tags, mismatched definition identities/versions, malformed tuples, and structurally invalid graphs fail closed. External references must still resolve against the host's exact active catalog/capability snapshot.

The current tuple contract is:

| Value | Relationship tuple |
|---|---|
| Nested GrammarAi node | [parent, slot, 0, child instance] |
| External ProtocolAi value | [parent, slot, 1, protocol/category ID, member symbol ID] |

There is one accepted proposal format; no development-only alternate tuple generation is treated as a compatibility promise.

## 10. Recommended implementation sequence

1. **Completed:** preserve ProtocolAi vocabulary/category/member identity separately from GrammarAi node-kind, slot, and instance identities. GrammarAi consumes opaque qualified references; the host resolver validates them against the request snapshot. Any richer global category metadata remains ProtocolAi-owned.
2. **Completed:** implement typed structural roles, required/optional/repeated cardinality, and ordered graph relationships.
3. **Completed:** implement a compact deterministic proposal contract with a current proposal marker and separate definition identity/version.
4. **Completed first vertical slice:** define and test IfStatement, ElseIfClause, ElseClause, Condition, and Body.
5. **Example added:** demonstrate host-owned scoped identifier reuse across requests. This is illustrative; production persistence and allocation remain host responsibilities.
6. **Implemented:** add independently composable expression, type, and member-declaration grammar resources over host-supplied ProtocolAi token identities. Continue with additional declaration families and a pinned positive/negative C# 11 conformance corpus; do not attempt a full compiler grammar.
7. **Implemented bounded domain resources:** RFC 8259 JSON, RFC 3986 URI-reference, XML 1.0 document structure, RFC 9110 §§5.1/5.5 generic HTTP field-line ABNF, and a 45-production dialect-neutral SQL SELECT core. Remaining candidates include HTTP/1.1 message syntax, additional SQL dialects, Python, JavaScript/TypeScript, YAML, and domain-specific command formats.

## 11. Explicit non-goals

- Building a C# compiler or replacing Roslyn.
- Implementing code generation as a GrammarAi responsibility.
- Treating a model response as trusted or executable.
- Owning application variable scope, identifier allocation, or conversation memory.
- Requiring source text tokenization as the primary route to use the knowledge map.
- Assuming every programming language shares one universal grammar.
- Making a diagnostic Describe() string into a wire format without a separately versioned contract.

## 12. URI reference grammar: bounded RFC 3986 structure

`UriReferenceGrammar` is the next non-C# domain resource. It models the RFC 3986 URI-reference alternatives (absolute URI and relative reference), hierarchical/relative path forms, authority paths, ordered path segments, and optional query and fragment suffixes. It consumes opaque host-supplied ProtocolAi token identities.

This is deliberately a **bounded structural map**, not an ABNF importer or URI implementation. Authority, scheme, path-segment, query, and fragment tokens are already lexically classified by the host. In particular, the host remains responsible for RFC character classes, percent-encoding validity, IP literals, registered names, port syntax, normalization, and complete RFC conformance. The distinct `SegmentNzNoColon` token role preserves the no-scheme relative-path boundary without making GrammarAi a lexer.

The grammar has 26 productions and is independently composable. It does not add a ProtocolAi dependency or introduce an ABNF formalism into the core model.

## 13. XML 1.0 document structure: bounded component grammar

`XmlDocumentGrammar` adds a bounded XML 1.0 document-structure resource with 19 productions. It represents the document root, optional declaration/doctype prolog arrangements, comments and processing instructions in miscellaneous positions, empty and paired elements, recursive nested content, character data, references, and CDATA sections. Its terminal identities are supplied by the host through ProtocolAi.

The component tokens are intentionally opaque. In particular, matching start/end element names, XML name and character productions, attribute uniqueness, namespace constraints, entity/reference expansion, DTD processing and validity, and XML well-formedness constraints that cross token boundaries remain host responsibilities. This is a structural composition resource, not an XML tokenizer, parser, DTD processor, or full XML conformance claim.

## 14. ABNF representation boundary

Internet-protocol ABNF is not silently normalized into the current CFG production model. The current model has ordered sequences, alternatives, recursion, and epsilon, but does not natively preserve ABNF repetition operators, octet ranges/sequences, case-sensitive string modes, case-insensitive rule names, incremental alternatives, or opaque prose values.

The immutable ABNF expression representation pinned to RFC 5234 plus RFC 7405 is implemented in `AbnfGrammarDefinition.cs`, with bounded structural validation and focused tests. It preserves alternation/concatenation, exact and bounded/unbounded repetition, case modes, octet numeric forms, opaque prose, explicit groups/options, and source-ordered `=` / `=/` contributions. Linking is case-insensitive and reports unresolved references. It is not an importer, parser, or recognizer. The separate `HttpFieldSyntaxAbnf` resource uses this model for a bounded RFC 9110 §§5.1/5.5 generic field-line slice; it is not a complete HTTP grammar. Any future lowering to `GrammarDefinition` must be explicit, budgeted, and semantics-preserving; octet matching, case modes, unresolved references, and prose values must not be approximated.

See [ABNF Representation Boundary](ABNF_REPRESENTATION_BOUNDARY.md) for the expression model, semantic distinctions, bounds, conversion rules, HTTP version boundaries, and implementation sequence. The bounded RFC 9110 §§5.1/5.5 field-line resource is implemented separately from the ABNF core; HTTP/1.1 message syntax and HTTP/2/3 framing remain separate future resources. The RFC 3986 URI-reference grammar remains independent.

## Verification status

The typed structural schema, graph instance model, versioned integer-first proposal codec, and scoped host-registry example are implemented and covered by repository CI. The ABNF expression model and bounded validator are implemented and covered by focused tests; `HttpFieldSyntaxAbnf` supplies a bounded RFC 9110 §§5.1/5.5 field-line slice, while broader RFC-derived conformance fixtures, source import, recognition, and lowering remain future work. `SqlSelectGrammar` supplies a 45-production dialect-neutral SELECT core; it is not a complete SQL standard or vendor dialect. The C# map consists of five independently composable slices (47 expression, 21 type, 98 member-declaration, 40 metadata, and 25 type-declaration productions), with a C# 11 profile and a pinned, representative Roslyn 4.11.0 test corpus. These are bounded structural resources, not a complete C# language map or a GrammarAi source parser; the compiler corpus validates selected dialect expectations only. The If/ElseIf/Else graph is likewise a focused structural slice. A structurally valid proposal remains untrusted data: semantic interpretation, identifier persistence, scope, authorization, and execution belong to the host.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>


## Current C# mapping inventory (verified 2026-11-11)

The following production counts and composition boundaries supersede the earlier preliminary counts and gap statements in this document:

| Resource | Current productions | Scope |
|---|---:|---|
| `CSharpExpressionGrammar` | 47 | Bounded precedence/associativity hierarchy, recursive postfix forms, and implicit-parameter expression-bodied lambdas |
| `CSharpTypeGrammar` | 21 | Qualified/generic/nullable/array/tuple type shapes |
| `CSharpDeclarationGrammar` | 98 | Selected member declarations, including attributes, explicit-interface forms, and block/expression-bodied finalizers |
| `CSharpMetadataGrammar` | 40 | Attribute syntax, generic parameter lists/variance, and constraint families |
| `CSharpTypeDeclarationGrammar` | 25 | Class, struct, interface, record class/struct, and delegate declaration shapes composed through opaque references |

The metadata grammar exposes reusable roots. They are not automatically attached to every declaration production: member declaration attribute attachment is explicit for the represented member families, parameter attributes have a distinct slot, and type-declaration composition consumes host-owned metadata references. Generic parameter variance is represented syntactically; declaration-context legality remains host-owned. The member grammar now includes explicit-interface method (block/expression-body), property, indexer, and custom-event forms, plus block/expression-bodied finalizers. The C# 11 profile and test-only Roslyn 4.11.0 corpus cover representative examples, not complete language conformance. Lambda coverage is deliberately narrow: implicit identifier parameters and expression bodies only; typed/modifier-bearing, async, anonymous-method, and block-bodied forms remain outside the resource. Object creation is limited to explicit host-supplied type references and constructor argument lists; object/collection initializers, target-typed creation, and array creation remain outside the resource.

The host/compiler remains responsible for name and type resolution, legal attribute targets, explicit-interface compatibility, finalizer name/context restrictions, modifier and parameter legality, constraint ordering/satisfiability, and semantic correctness. GrammarAi validates structure; it does not parse source or establish that a proposal is executable.

