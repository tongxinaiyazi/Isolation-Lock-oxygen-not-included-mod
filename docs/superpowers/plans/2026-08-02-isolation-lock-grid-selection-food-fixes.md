# Isolation Lock Grid, Selection, and Food Fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Correct the Isolation Lock world anchor, restore its standard selection panel, and prevent Duplicants from selecting or continuing to fetch food in locked cells.

**Architecture:** Keep the existing one-cell registry and KAnim asset layout. Correct the SCML source transform, restore the standard `KSelectable`, and add a Duplicant-only filter at the vanilla edible candidate boundary plus an active `EatChore` cancellation check when locks change.

**Tech Stack:** C# 10, .NET Standard 2.1, Harmony, ONI U59/build 744825 assemblies, kanimal-SE, PowerShell, console contract tests.

## Global Constraints

- Project root remains `D:\SOFTWARE\项目\缺氧mod` on branch `feature/isolation-lock`.
- Do not add PLib or bundle game/runtime assemblies.
- Preserve instant zero-cost construction, overlap behavior, Chinese localization, and version `0.1.0`.
- Only ordinary and Bionic Duplicants are restricted; critters, robots, sweep bots, auto-sweepers, transport, and automation remain unaffected.
- Use test-first changes and observe every new regression test fail for the intended reason before production edits.

---

### Task 1: Correct the world animation anchor

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`
- Modify: `assets/source/isolockx.scml`
- Regenerate: `assets/generated/isolockx.png`
- Regenerate: `assets/generated/isolockx_build.bytes`
- Regenerate: `assets/generated/isolockx_anim.bytes`

**Interfaces:**
- Consumes: `AssetSourceHasIndependentSymbolsAndGridOffset()` and kanimal-SE.
- Produces: `off`, `on`, and `place` KAnim transforms with `translate Y=-50`; `ui` remains `Y=0`.

- [ ] **Step 1: Change the asset contract test to require SCML Y `25` for `off`, `on`, and `place`.**

- [ ] **Step 2: Run `dotnet run --project tests/IsolationLock.Tests/IsolationLock.Tests.csproj -c Release` and verify failure reports `Expected 25, got -25`.**

- [ ] **Step 3: Change only the three world animation object Y values in `assets/source/isolockx.scml` from `-25` to `25`.**

- [ ] **Step 4: Regenerate the KAnim with `kanimal-cli kanim -o assets/generated assets/source/isolockx.scml`, normalize output names if required, and run `tools/Fix-KAnimHeader.ps1` with the generated element and frame counts.**

- [ ] **Step 5: Dump the generated KAnim and verify `off`, `on`, and `place` report `translate 0 -50`, while `ui` reports `translate 0 0`; rerun the console tests and verify PASS.**

### Task 2: Restore standard building selection

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`
- Modify: `src/IsolationLock/IsolationLockConfig.cs`

**Interfaces:**
- Consumes: the standard `KSelectable` created by `BuildingTemplates.CreateBuildingDef`.
- Produces: a clickable Isolation Lock with the standard information panel and existing instant-remove user menu button.

- [ ] **Step 1: Add a source contract test that rejects `selectable.IsSelectable = false` in `IsolationLockConfig.cs`.**

- [ ] **Step 2: Run the console tests and verify the new test fails because the disabling assignment is present.**

- [ ] **Step 3: Remove the `DoPostConfigureComplete` override that disables selection; do not add a custom collider or selection layer.**

- [ ] **Step 4: Rerun the console tests and verify the selection contract passes.**

### Task 3: Block edible candidates and active EatChore targets

**Files:**
- Modify: `src/IsolationLock.Core/IsolationRules.cs`
- Modify: `tests/IsolationLock.Tests/Program.cs`
- Modify: `src/IsolationLock/WorkPatches.cs`
- Modify: `src/IsolationLock/IsolationLockRegistry.cs`

**Interfaces:**
- Produces: `IsolationRules.CanUseTarget(bool isDuplicant, int targetCell, Func<int, bool> isLocked) : bool`.
- Consumes: `FetchManager.IsFetchablePickup_Exclude(KPrefabID, Storage, float, HashSet<Tag>, Tag[], Storage)` and `RationMonitor.Instance.GetEdible()`.

- [ ] **Step 1: Add core tests proving a Duplicant cannot use a locked target, a non-Duplicant can, and an unlocked target remains usable.**

- [ ] **Step 2: Add source contract checks requiring a `FetchManager.IsFetchablePickup_Exclude` patch and an `EatChore` branch in active-target detection.**

- [ ] **Step 3: Run the console tests and verify failures are caused by the missing `CanUseTarget` API and missing game patches.**

- [ ] **Step 4: Implement `CanUseTarget` as `!isDuplicant || !isLocked(targetCell)` with a null guard for `isLocked`.**

- [ ] **Step 5: Add a Harmony postfix for the `Tag[]` edible candidate overload. Preserve a false vanilla result; when true, set it false only if `destination` has `MinionIdentity` and the candidate `Pickupable.GetCell()` is locked.**

- [ ] **Step 6: Extend `IsolationLockRegistry.ChoreIntersectsLockedCell` so an active `EatChore` resolves its Duplicant master's `RationMonitor.Instance.GetEdible()` and treats the edible's cell as the work target.**

- [ ] **Step 7: Run all console tests and the Release build; verify all tests pass and the build has zero warnings and zero errors.**

### Task 4: Package, install, and smoke test

**Files:**
- Modify: `docs/SMOKE_TEST_2026-08-01.md`
- Regenerate: `dist/IsolationLock.zip`
- Install: `C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock`

**Interfaces:**
- Consumes: `tools/Build-Package.ps1 -Install`.
- Produces: matching Release, installed, and ZIP DLLs without bundled game/runtime assemblies.

- [ ] **Step 1: Run `powershell -ExecutionPolicy Bypass -File tools/Build-Package.ps1 -Install`; verify all tests pass, Release build has zero warnings/errors, and the package script confirms no forbidden assemblies.**

- [ ] **Step 2: Compare SHA256 hashes for the Release DLL, installed DLL, and DLL extracted from the ZIP; require all three to match.**

- [ ] **Step 3: Launch ONI, wait for the main menu, close it normally, and check `Player.log` for successful IsolationLock loading with no mod-specific Harmony, animation, or resource errors.**

- [ ] **Step 4: Record automated and log evidence in `docs/SMOKE_TEST_2026-08-01.md`, explicitly leaving the three visual/gameplay scenarios for user confirmation if no reliable save automation is available.**
