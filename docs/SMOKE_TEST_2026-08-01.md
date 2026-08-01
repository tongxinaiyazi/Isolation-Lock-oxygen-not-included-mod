# Isolation Lock 0.1.0 verification record

Date: 2026-08-01  
Game: Oxygen Not Included U59, build 744825  
Installed DLC context: Spaced Out (`EXPANSION1_ID`)

## Automated checks

- All 9 core rule and registry tests passed.
- `Release` build completed with 0 warnings and 0 errors.
- The Dev-install DLL SHA-256 matched the freshly built DLL byte for byte.
- The game loaded the final Dev-install DLL and animation content, then reached
  the main menu.
- The final `Player.log` contained `Loading MOD dll: IsolationLock.dll`,
  `[IsolationLock] 0.1.0 loaded`, and `-- MAIN MENU --`.
- No error, exception, missing-resource, invalid-resource, or Harmony failure
  associated with `IsolationLock` or `isolockx` was found in that run.

## Manual sandbox checks still required

The current Codex environment did not expose a Windows UI-control executor, so
the interactive sandbox scenarios in the README were not automated. Before a
public release, manually verify overlapping and drag placement, instant
zero-inventory construction/removal, Duplicant evacuation and adjacent-work
blocking, robot/auto-sweeper exclusions, unchanged environmental simulation,
underlying-object selection, and save/reload behavior.
