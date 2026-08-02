# Isolation Lock 0.1.0 verification record

Date: 2026-08-02
Game: Oxygen Not Included U59, build 744825  
Installed DLC context: Spaced Out (`EXPANSION1_ID`)

## Automated checks

- All 18 core, registry, KAnim-source, selection-source, food-access-source,
  and localization-contract tests passed.
- `Release` build completed with 0 warnings and 0 errors.
- The Dev-install DLL SHA-256 matched the freshly built DLL byte for byte.
- The generated KAnim dump contains independent `isolockx`, `place`, and `ui`
  symbols. World and placement elements have Y translation `-75`; the `ui`
  element remains centered at Y translation `0`.
- The standard building `KSelectable` remains enabled, matching the Scaffolds
  interaction pattern instead of suppressing the Isolation Lock information
  panel.
- Duplicant edible candidate filtering now rejects locked-cell food at the
  vanilla per-candidate boundary, while active `EatChore` and
  `BingeEatChore` targets are stopped when a lock is placed. The filter is
  gated on `MinionIdentity`, so non-Duplicant automation and robots keep the
  vanilla result.
- English, `zh`, and `zh_klei` translation files are present in both the Dev
  install and Workshop ZIP. The Chinese files contain all eight config-field
  translations, including `免费即时建造！` and the filter tooltip `仅拆除隔离锁`.
- The custom deconstruction filter registers the exact ONI
  `FILTERLAYERS.ISOLATIONLOCK.NAME` and `.TOOLTIP` keys; PO overloads select
  the Chinese or English values according to the active game locale.
- The game loaded the final Dev-install DLL and animation content, then reached
  the main menu.
- The final `Player.log` contained `Loading MOD dll: IsolationLock.dll`,
  `[IsolationLock] 0.1.0 loaded`, and `-- MAIN MENU --`.
- No error, exception, missing-resource, invalid-resource, or Harmony failure
  associated with `IsolationLock` or `isolockx` was found in that run.
- The Release, Dev-install, and Workshop ZIP DLL SHA-256 values all matched.
- The Workshop ZIP contains 15 entries and no bundled game/runtime assemblies.
- The package metadata remained version `0.1.0`, API version `2`, and minimum
  supported build `744825`; packaged files contain no local developer paths.

## Manual sandbox checks still required

The current Codex environment did not expose a Windows UI-control executor, so
the interactive sandbox scenarios in the README were not automated. Before a
public release, first confirm that the red/black overlay aligns with all four
edges of its logical cell; Chinese displays `隔离锁` and `仅拆除隔离锁`; English
displays `Isolation Lock` and its English filter tooltip; and the dedicated
filter removes only Isolation Locks. Also confirm that clicking the overlay
opens its information panel and a Duplicant neither selects nor continues
fetching food from a locked cell while still choosing available food outside
it. Then verify overlapping and drag placement, instant zero-inventory
construction/removal, Duplicant evacuation and adjacent-work blocking,
robot/auto-sweeper exclusions, unchanged environmental simulation,
underlying-object selection, and save/reload behavior.
