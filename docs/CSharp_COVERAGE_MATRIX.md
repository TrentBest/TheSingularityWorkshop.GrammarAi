<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# C# 11 structural coverage matrix

## Purpose and evidence rules

This matrix inventories the bounded C# resources on development. It is a structural-map coverage audit, not a language-conformance declaration. The declared profile is C# 11, but CSharpGrammarProfile is metadata: it does not filter productions or make the resources a complete C# grammar.

Three kinds of evidence are kept separate:

1. **GrammarAi structural evidence**: production definitions and focused tests show which shapes the library can represent.
2. **Compiler-dialect evidence**: CSharp11CompilerCorpusTests uses test-only Roslyn 4.11.0 to compile/reject selected snippets under explicit language versions. It does not invoke GrammarAi on source text.
3. **Host-owned evidence and behavior**: token identity, lexical recognition, opaque cross-resource structures, name/type resolution, contextual legality, and semantic checks are not implemented by these resources.

Classification:
- **Represented** — an explicit structural production family exists and has focused GrammarAi tests.
- **Partial** — a useful subset exists, with material syntax families intentionally absent or delegated.
- **Opaque / host-owned** — the resource composes an external structure or depends on host-provided tokens; no claim is made about that external structure's completeness.
- **Not modeled** — no production family is present in the audited C# resources.

## Resource-level coverage

| Resource | Production count | Classification | Represented surface | Material omissions / boundaries |
|---|---:|---|---|---|
| Expressions | 47 | Partial | Assignment by identifier; conditional and null-coalescing; logical, bitwise, equality, relational, shift, additive and multiplicative precedence; unary operators; identifiers/literals as primaries; parenthesized expressions; recursive member access, invocation and element access; implicit-parameter expression-bodied lambdas; explicit-type object creation with empty or comma-separated constructor arguments. | Assignment left side is identifier-only. Lambda support excludes typed/modifier-bearing parameters, async lambdas, anonymous methods, and block-bodied lambda bodies. Object initializers, target-typed creation, array creation, casts, is/as, patterns, switch expressions, await, throw, typeof, default, nameof, interpolated strings, ranges/index-from-end, null-forgiving, with, query expressions, and stackalloc remain unmodeled. Object-creation type references are opaque host-supplied symbols; literal and identifier lexical forms are host-tokenized. |
| Types | 21 | Partial | Qualified named types, generic type arguments, nullable forms, array ranks, tuple types. | Aliases, predefined-type spellings as distinct forms, pointer/function-pointer types, tuple element names, nullable-reference annotations, dynamic, ref-like type forms, and other newer/special type syntax are not explicitly modeled. Array rank limits are semantic/host concerns. |
| Member declarations | 98 | Partial | Methods, properties, fields, constructors and base/this initializers, parameters/defaults, indexers, field-like and custom events, ordinary and checked unary/binary operators, implicit/explicit conversions, explicit-interface method/property/indexer/event forms, finalizers; declaration and parameter attribute references are composed. | Type, expression, block, attribute, generic-method parameter/constraint, parameter-attribute, and explicit-interface structures are opaque host references. Generic method metadata is composed through references, not parsed here. Generic constraints and parameter modifiers are not expanded into this member slice. Modifier, operator-symbol, accessor and contextual legality are host-owned. |
| Metadata | 40 | Partial | Attribute sections/targets, qualified attribute names, attribute argument boundaries, generic parameter lists and in/out variance, class/class?, struct, unmanaged, notnull, default, type and new() constraint families. | Attribute argument contents are opaque references. Target designators, names, type/expression references and contextual validity are host-owned. Metadata roots are independently composable; they are not automatically attached to every declaration. Constraint ordering, satisfiability and language-context legality are external. |
| Type declarations | 25 | Partial | Class, struct, interface, record class, record struct and delegate shapes; optional attribute sections, modifiers, generic parameters, base lists, constraints, and explicit positional-record parameter lists. | Attribute sections, generic parameter lists, constraints, base-type lists, type bodies and delegate parameter lists are opaque host-owned references. Namespace/compilation-unit structure, enum declarations, global statements, and member/type-body contents are not defined by this resource. |

The production counts above are source-derived from the current definitions and match docs/CSharp_GRAMMAR_PROFILE.md.

## Syntax-family disposition

| C# syntax family | Disposition | Owning resource / boundary | Notes |
|---|---|---|---|
| Expression precedence and associativity | Partial | Expression grammar | Core operator hierarchy exists; not every C# expression form or assignment target exists. |
| Primary/postfix expressions | Partial | Expression grammar | Identifier/literal, grouping, member access, invocation, element access, and explicit-type object creation with constructor arguments; object initializers, target-typed creation, and array creation are absent. |
| Lambda expressions | Partial | Expression grammar | Supports `x => expression`, `() => expression`, and `(x, y) => expression` with implicit identifier parameters and expression bodies. Typed/modifier-bearing parameters, async forms, anonymous methods, and block bodies are not modeled. |
| Pattern matching / switch expressions | Not modeled | Future expression-resource decision | No pattern grammar or switch-expression arms. |
| Query expressions | Not modeled | Future expression-resource decision | No query-clause family. |
| Named/generic/qualified types | Partial | Type grammar | Explicit recursive qualified names and generic argument lists. |
| Nullable and array types | Partial | Type grammar | Nullable suffix and array-rank shape exist; nullable-reference semantics and full type universe do not. |
| Tuple types | Partial | Type grammar | Tuple structure exists; element names are excluded. |
| Pointer/function-pointer types and aliases | Not modeled | Type grammar | Explicitly excluded by source remarks. |
| Class/struct/interface/record/delegate declarations | Partial | Type-declaration grammar | Declaration shells compose host-owned body/base/constraint/metadata structures. |
| Enum declarations and namespace/compilation-unit structure | Not modeled | Separate declaration-family decision | No corresponding root productions in this resource. |
| Methods/properties/fields/constructors/indexers/events/operators/conversions/finalizers | Partial | Member-declaration grammar | Broad member-family coverage, but many constituent structures remain opaque and contextual restrictions are external. |
| Attributes and generic constraints | Partial | Metadata grammar | Attribute arguments and type/expression values are opaque; legality is not established. |
| Lexing, directives and preprocessing | Opaque / host-owned or not modeled | Host boundary | No source tokenizer, preprocessor, macro expander, or directive grammar is claimed. |
| Name lookup, overload resolution, type checking and binding | Opaque / host-owned | Host/compiler boundary | These are semantic operations, not structural-map behavior. |

## Existing focused test evidence

- CSharpExpressionGrammarTests: postfix member/invocation/element access; empty and non-empty invocation argument lists; implicit-parameter lambda forms and ordered parameter lists; explicit-type object creation with empty/non-empty constructor arguments; required nonzero host token identities.
- CSharpTypeGrammarTests: named/qualified/generic/nullable/array/tuple forms; array-rank comma shape; required token identities.
- CSharpDeclarationGrammarTests: member kinds and parameter shapes; explicit-interface references; finalizer body forms; empty/repeated lists; token identity validation.
- CSharpMetadataGrammarTests: attribute sections/argument boundaries; generic parameters and constraint families; token identity validation.
- CSharpTypeDeclarationGrammarTests: type declaration kinds and metadata slots; token identity validation.
- CSharp11CompilerCorpusTests: selected positive C# 11 snippets, selected earlier-version feature boundaries, and malformed/incomplete negative snippets using Roslyn 4.11.0.

These tests are representative and focused; they do not enumerate or prove complete C# 11 syntax coverage. The Roslyn corpus is compiler-dialect evidence only.

## Gap-ranked next work

The following order prioritizes reusable structural value and testability, not raw syntax volume.

1. **Close the inventory with paired structural tests for existing claims.** For every currently represented family, add/retain positive and negative GrammarAi-owned structural instances/proposals where the API supports them. Compiler snippets should be mapped to the structural resource(s) they are intended to exercise; a compiler pass alone must never be counted as GrammarAi coverage.
2. **Expression gaps: richer creation forms next.** The bounded implicit-parameter, expression-bodied lambda slice and explicit-type object creation with constructor arguments are represented and tested. Next evaluate object/collection initializers, target-typed creation, and array creation with explicit host-owned initializer/type boundaries; typed/modifier-bearing and async lambdas, block bodies, patterns/switch expressions, query expressions, and newer forms remain separately scoped.
3. **Type gaps: predefined/alias and pointer-family decision.** Decide whether these are worthwhile independent structural shapes or should remain host-normalized references. Do not silently broaden the current named-type contract.
4. **Declaration completeness: namespaces, enums and compilation-unit shells.** Treat these as a separate resource or explicit higher-level composition rather than expanding member declarations beyond their domain.
5. **Only after C# gaps are prioritized, design the separate C++ baseline.** Use C++20 as a proposed target, not a support claim. Template/dependent-name forms, nested declarators and preprocessing boundaries should stress-test the generic structural model before any C++-specific escape hatch is introduced.

## Non-goals and guardrails

- No Roslyn/compiler dependency in the GrammarAi runtime or package.
- No source parsing, tokenization, preprocessing, semantic analysis, type checking, compilation, trust evaluation, authorization or execution claim.
- No duplicate vocabulary registry: stable token identities remain ProtocolAi-owned and host-supplied.
- No claim of complete C# 11 conformance or C++ support from representative compiler fixtures.
- Each new language/resource family must have an explicit baseline, source provenance, structural tests, compiler-dialect fixtures where useful, and documented omissions.


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
