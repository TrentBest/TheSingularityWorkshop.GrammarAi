<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-11-12 UTC (refreshed 06:19 UTC)  
**Scope:** permanent branches and master-only history  
**Disposition:** audit and preservation only. No merge, reset, force-push, or branch deletion has been performed.

## Live branch evidence

- `master`: `5d8ffa0cc80d570380ecbab3b10e79a9f695dcba`
- `development`: `3d96439858602a966254922d31b9c6a4b272061b`
- Live branch inventory: exactly `master` and `development` (pagination exhausted; no further branches).
- Live open pull requests: zero.
- GitHub comparison from the merge base `0455d9d180b10b86bce5ab13b5aa6ee0a133b60a`: development is **468 commits ahead** and **29 commits behind** master.
- The branch count is compliant; the histories are **not reconciled**. The current branch inventory contains no noncanonical branch, so there is no surplus branch to mark READY FOR OWNER DELETION. The ahead/behind counts are history facts, not permission or evidence that merging is safe.

## Master-only history and net file differences

The 29 master-only commits were enumerated. Most are repeated Sith evidence refreshes; the distinct changes include the initial Sith evaluator/badge, README badge/documentation changes, shared Workshop identity/standard links, a ProtocolAi usage-map link, and an earlier C# expression grammar test. The branch comparison shows a small net set of file differences rather than 29 independent source changes.

The relevant content was inspected and dispositioned:

- `.github/workflows/sith-policy.yml`: the master version checks out the default branch for every push. The development version is the corrected branch-aware workflow: push events check out/update the pushed branch, delete events use the default branch, and schedule/manual runs use the default branch. Preserve the development implementation; do not copy the older master workflow over it.
- `README.md`: master has the earlier long-form README. Development has the newer 22-section guide and current API/domain links. The Sith badge has now been placed in the development README badge group, and the README's release description and footer alt text were corrected.
- `assets/sith-policy.json`: master evidence is stale (2026-11-11); development evidence is current for the successful 2026-11-12 evaluation at `917b7b4` (Sith run #43166436602, evaluated 06:12:18 UTC). Do not copy stale evidence.
- `assets/sith-policy.svg`: the inspected master and development assets are identical.
- `docs/SITH_POLICY.md`: policy documentation has been carried into development and corrected to describe branch-aware evidence updates and the separate explicit NuGet authorization boundary.
- `tests/GrammarAi.Tests/CSharpExpressionGrammarTests.cs`: master has an older 20-production expression test; development has the current 39-production expression grammar tests covering postfix member access, invocation, and element access. Preserve the development tests; do not restore the older test file.

No master-only content discovered in this audit justifies merging or resetting either permanent branch. This is a content disposition, not a claim that the histories have been reconciled.

## Development work represented by the current line

- Integer-first production grammar and external ProtocolAi references.
- Typed structural node kinds, contextual slots, graph instances, cardinality/order validation, and bounded deterministic proposal encoding.
- External category slots with qualified identities, host-supplied resolution, tagged v2 tuples, and legacy v1 read compatibility.
- Observer-condition and gate-transition-intent schema, with evidence evaluation and authorization remaining host-owned.
- Bounded composable C# expression, type, metadata, declaration, and type-declaration grammar resources.
- Updated observer integration boundaries, explicit FSM_Foundry workflow ownership guidance, a fail-closed live Sith publish preflight, Sith policy documentation, and current branch reconciliation evidence.

## Verification

- Package GrammarAI run [#43166436706](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/43166436706) on commit `917b7b4b794de42372342683bf9493085ae7cd2d`: **success**. Build, tests with coverage, Codecov upload, package creation, packaged-documentation checks, clean-consumer installation, and artifact uploads all passed. The NuGet publish job was **skipped**.
- Sith Policy run [#43166436602](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/43166436602) on the same commit: **success**. It refreshed branch evidence in the subsequent evidence-only commit `3d96439858602a966254922d31b9c6a4b272061b`.
- The package verification covers the latest source/documentation commit; the only later commit is the Sith evidence refresh. The Package GrammarAI run completed fully, including post-job cleanup. The manual-dispatch `sith_policy_gate` path was not exercised by this push-triggered run (it was correctly skipped); it remains unverified until a manually dispatched publish-preflight test. A superseded overlapping Sith run encountered a non-fast-forward push while several documentation commits were being written in quick succession; the final serialized run succeeded and refreshed evidence. No source changes were lost and no package was published.
- No package was published. No merge, release, deployment, or branch deletion occurred.

## Remaining work

- [ ] Review the full patch-level history of the 29 master-only commits if a future reconciliation/merge is proposed; this ledger records the enumerated commit subjects and the net content dispositions above.
- [x] Confirm the Foundry-boundary documentation and publish-preflight workflow on the exact latest code/documentation commit; Package GrammarAI and Sith Policy both passed, with only a subsequent Sith evidence refresh.
- [ ] Audit the complete public API and package contents before any future release candidate.
- [ ] Reconcile version/readme/release notes only after the public contract is stable.
- [ ] Obtain explicit repository-owner approval before merging, resetting, force-pushing, or deleting anything.

**Branch inventory is compliant (exactly `master` + `development`); there are no noncanonical branches and therefore no READY FOR OWNER DELETION entries. Branch history remains divergent (development +468 / master +29); preserve both heads and defer any reconciliation to an explicit owner decision. Foundry lifecycle ownership is explicit in the consuming and AI Exchange guides. The manual publish preflight verifies the live inventory and fresh matching Sith evidence; the NuGet publish job remains hard-disabled. Package verification passed and publication was skipped.**

## Current re-audit — 2026-12-06 PST

This section supersedes the November branch-inventory statement above for the current live inventory.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- The noncanonical branch has an open documentation-only [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21), with two commits ahead of its merge base and 19 commits behind current `development`.
- Its only patch paths are the rename from `docs/ecosystem-adoption/FSM_Foundry.md` to `docs/ecosystem-adoption/FSM_Execution.md` (31 lines added, 31 removed). The source-informed FSM_Execution assessment has now been ported to `development` in commit [`94a3bd9`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/94a3bd9b0e6883f26687364cc4ac8e9bc1ecf89a); the old FSM_Foundry path was removed in [`6a7b03a`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/6a7b03ae4e2e432e71ed3dfafd253623c5dca920).
- The adoption index, ecosystem audit, and AI Exchange ownership description now use FSM_Execution in commits [`89d24a8`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/89d24a8799b76c4bbe50adaa3f4c5dd8abd74d4c), [`55789d4`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/55789d4d4dfd75e257e3bb50ca590053aa17e66f), and [`4fe2d81`](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/commit/4fe2d8167712a2d5c0f853af07e6749a65720736).
- No source/runtime dependency was added. The assessment explicitly recommends no current GrammarAi dependency for FSM_Execution's existing fixed version-1 workflow contract; revisit only for a genuinely shared, externally authored plan language.
- **Disposition:** the PR's useful documentation content is integrated into `development`. PR #21 is now redundant and can be closed by the owner. After it is closed, `chore/rename-execution-adoption-doc` is **READY FOR OWNER DELETION**. No branch has been deleted here.
- Sith evidence remains NON-COMPLIANT until the extra branch is removed and a fresh evaluator run records exactly `development` + `master`.

The GrammarAi Pages artifact passed at portal revision `32bfdbd7389479d7ad0ba4a14a131eb16a12331f` and workflow revision `e65f39554670b67d97f96a1d256cdf80fcbf01d8` in [run #47737925851](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47737925851); deployment was skipped. Package verification passed at [run #47737925423](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47737925423), including build, tests/coverage, pack, packaged-documentation checks, and clean-consumer installation; NuGet publication was skipped. The latest Sith evidence refresh at `87fbfd98930b76c734b9bb4118e6e8354654935c` still records NON-COMPLIANT because the extra documentation branch remains. No package publication or Pages deployment was authorized.


## Current re-audit — 2026-12-07 UTC

This section supersedes all earlier live-inventory and readiness statements above.

- Live permanent refs: `development` at `ad08c8668d94b41c3f9c81fdbfc0cff6d41b282f`, and `master` at `be1eea9b77832d5a55658c0a28d928f17730c890`.
- One noncanonical branch remains: `chore/rename-execution-adoption-doc` at `9e5fe28907325e9edccb4e8415dd8c55e20fd183`.
- [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) remains open and draft. Its documentation-only rename/assessment content is already present on `development`; the branch is redundant, but it is not deleted here. Close the PR first, then the owner may manually delete the branch.
- The latest recorded GrammarAi Sith evaluator run [#47738114094](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47738114094) failed because the live inventory contains three branches rather than exactly `development` and `master`. The policy evidence file correctly records `NON-COMPLIANT`.
- Package verification [#47738114111](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47738114111) passed build, tests/coverage, pack, packaged-documentation-path checks, clean-consumer installation, and artifact upload at source/documentation revision `dd8ee07391ef9d04261c7754e0190b32e2d7e696`; publication was skipped. The documentation-only audit refreshes now at `10475445a92f1cfbfd2fb3faa3dd29ac408dda8c` have a fresh package verification running at [#47940972383](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47940972383).
- The GrammarAi Pages artifact passed at portal revision `32bfdbd7389479d7ad0ba4a14a131eb16a12331f` and workflow revision `e65f39554670b67d97f96a1d256cdf80fcbf01d8` in [run #47737925851](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/47737925851); the deployment job was skipped.
- StoryBuilder's destination register now points to the latest GrammarAi evidence in [commit `cb2c201e73a5210b0bfd43830e737321406f845e`](https://github.com/TrentBest/StoryBuilder/commit/cb2c201e73a5210b0bfd43830e737321406f845e). Its Pages artifact and pinned CiAi contract validation passed at [run #47940882251](https://github.com/TrentBest/StoryBuilder/actions/runs/47940882251); deployment was skipped. StoryBuilder's exact-head .NET validation is still running at [run #47940882380](https://github.com/TrentBest/StoryBuilder/actions/runs/47940882380).

No merge, branch deletion, force-push, package publication, or Pages deployment was performed. The permanent-branch policy remains blocked solely by the extra documentation branch and its open PR.


## Current owner review — 2026-12-13 18:06Z

This section supersedes the 2026-12-07 live inventory and readiness statements above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- The extra branch is the head of open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21), head SHA `9e5fe28907325e9edccb4e8415dd8c55e20fd183`, base `development`. Current comparison: **2 commits ahead / 147 behind**; its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment.
- The source-informed assessment and path correction are already on `development`; compare shows no additional unique implementation. **Disposition: READY FOR OWNER DELETION once PR #21 is closed.** Do not merge the stale branch into development; do not close the PR or delete the branch automatically.
- The Sith Policy failure is a final publishing/deployment gate, not a reason to stop active development. Keep development work on `development`; a fresh policy evaluation should pass once the owner closes PR #21 and deletes the redundant branch, leaving exactly `development` + `master`.
- Latest policy evidence [run #49144603244](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49144603244) correctly fails closed on the three-branch inventory. No publication/deployment gate was bypassed.
- The new FPS-only Language Foundry artifact passed [Pages run #49144603524](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49144603524), including JavaScript syntax validation and artifact upload. It is not deployed and has not yet received independent browser/accessibility acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:10Z

This section supersedes the 18:06Z comparison and Pages evidence above.

- Live branch inventory: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- The extra branch is open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21), head `9e5fe28907325e9edccb4e8415dd8c55e20fd183`, base `development`. Current compare: **2 commits ahead / 166 behind**; its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment.
- The useful document is already on `development`; no unique implementation remains on the side branch. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49145092795](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49145092795) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- The current FPS-only Language Foundry artifact passed [Pages #49145025125](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49145025125), including touch/reduced-motion/experience-contract checks and JavaScript syntax validation. Artifact ID `16689545249`, 11,066 bytes, SHA-256 `35c6b407136d8ef3689c09d05aa0fd1d71f261c4210aa1d00583d7a5eb6bde4f`. It is not deployed and has not received independent browser/accessibility acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:14Z

This section supersedes the earlier comparison and Pages evidence above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- Open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) is 2 commits ahead / 177 behind at this comparison. Its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment; the useful content is already on `development`. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49145502517](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49145502517) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- The FPS-only Language Foundry artifact passed [Pages #49145501966](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49145501966), including five-beat/skip/replay checks, touch/reduced-motion assertions, experience-contract checks, and JavaScript syntax validation. Artifact ID `16689811024`, 12,657 bytes, SHA-256 `9357e7f7b94f2d93d0430b656d82c5823629fa595bb455c2108a4b9a49494add`. It is not deployed and has not received independent browser/accessibility acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:21Z

This section supersedes the 18:14Z branch and Pages snapshot above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- Open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) is 2 commits ahead / 194 behind at this comparison. Its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment; the useful document is already on `development`. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49146253576](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253576) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- [Package #49146253628](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253628) and [Pages #49146253828](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146253828) passed on source `2d706586`. The Pages artifact includes the 3D FPS cinematic, accessible companion route, and dynamically generated source/run Evidence Hatch. Artifact ID `16689940851`, 14,961 bytes, SHA-256 `0d3188b3b7aaac60edf6f9271b677b1a1342bccc26e64fb86629087a90c39470`. It is not deployed and has not received independent browser/device acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:24Z

This section supersedes the 18:21Z branch and Pages snapshot above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- Open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) is 2 commits ahead / 212 behind at this comparison. Its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment; the useful document is already on `development`. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49146559077](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559077) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- [Package #49146558994](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146558994) and [Pages #49146559327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559327) passed on source `d467534`. The Pages artifact includes the FPS cinematic, accessible companion route, interactable 3D Evidence Hatch, and generated exact source/run manifest. Artifact ID `16689772731`, 14,952 bytes, SHA-256 `124ebac2b3d8fb334ef25ac731b8e3c136482236d2d4f44ad08d770474482373`. It is not deployed and has not received independent browser/device acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:26Z

This section supersedes the 18:24Z branch and package snapshot above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- Open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) is 2 commits ahead / 218 behind at this comparison. Its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment; the useful document is already on `development`. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49146695373](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146695373) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- [Package #49146695330](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146695330) passed the latest documentation package checks. The latest Pages artifact remains [#49146559327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559327), with the interactable Evidence Hatch, optional accessible companion, and exact source/run manifest. Artifact ID `16689772731`, 14,952 bytes, SHA-256 `124ebac2b3d8fb334ef25ac731b8e3c136482236d2d4f44ad08d770474482373`. It is not deployed and has not received independent browser/device acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.


## Current owner review — 2026-12-13 18:27Z

This section supersedes the 18:26Z branch and package snapshot above.

- Live branches: `development`, `master`, and `chore/rename-execution-adoption-doc`.
- Open draft [PR #21](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/pull/21) is 2 commits ahead / 223 behind at this comparison. Its only patch paths are the add/remove rename of the same 31-line FSM_Execution adoption assessment; the useful document is already on `development`. **READY FOR OWNER DELETION after PR #21 is closed.** Do not merge, close, or delete automatically.
- [Sith Policy #49146832150](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146832150) correctly fails closed on three branches. This is the final publishing/deployment gate, not a reason to stop development on `development`.
- [Package #49146837700](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146837700) passed the latest documentation package checks. The latest Pages artifact remains [#49146559327](https://github.com/TrentBest/TheSingularityWorkshop.GrammarAi/actions/runs/49146559327), with the interactable Evidence Hatch, optional accessible companion, and exact source/run manifest. Artifact ID `16689772731`, 14,952 bytes, SHA-256 `124ebac2b3d8fb334ef25ac731b8e3c136482236d2d4f44ad08d770474482373`. It is not deployed and has not received independent browser/device acceptance.

No branch deletion, PR closure, merge, force-push, NuGet publication, Pages deployment, or master write has been performed.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
