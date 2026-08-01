# ONI “Isolation Lock” Mod Implementation Plan

## Goal

Create a 1×1 zero-cost overlay building named **Isolation Lock / 隔离锁** for
Oxygen Not Included U59 (build 744825). It blocks normal and bionic Duplicants
from entering its cell or working on targets occupying that cell while leaving
the simulation, player controls, critters, robots, automation, conduits, wires,
rails, tiles, and backwalls unchanged.

## Project setup

- Root: `D:\SOFTWARE\项目\缺氧mod`
- Mod target framework: `netstandard2.1`
- Harmony API: 2
- Development branch: `feature/isolation-lock`
- Game assemblies: `E:\steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded_Data\Managed`
- Development install: `C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock`

## Required behavior

- Building ID `IsolationLockBuilding`, 1×1, `ObjectLayer.FillPlacer`,
  `BuildLocationRule.Anywhere`, drag-build enabled, Base menu, no research.
- Placement and removal are immediate, free, and require no Duplicant labor.
- The overlay may share a cell with normal buildings, tiles, natural solids,
  backwalls, wires, automation wires, conduits, and rails. It cannot share its
  `FillPlacer` layer with Scaffolds.
- Duplicants may leave a locked cell but may not enter it. Existing paths are
  invalidated when locks change. A Duplicant with no exit is never teleported.
- A Duplicant cannot work on or pick up a target whose cell or building
  footprint intersects a lock, even when the usable offset is adjacent.
- Existing orders remain; active matching chores stop and become eligible
  again after the lock is removed.
- Critters, Sweepy, other robots, auto-sweepers, rails, automation, gas,
  liquid, light, and heat remain unaffected.
- Normal selection of underlying objects remains usable. If necessary, the
  overlay is non-selectable and is removed through its deconstruction filter.

## Deliverables and verification

- English and Simplified Chinese localization.
- Original transparent red/black no-entry-frame animation and preview art.
- Automated tests for traversal rules, target intersection, duplicate
  registration, removal, and concurrent snapshot reads.
- Release build, development installation, player-log smoke test, README,
  license, and `dist/IsolationLock.zip` Workshop-ready package.

