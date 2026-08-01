# Isolation Lock 0.1.0 verification record

Date: 2026-08-01  
Game: Oxygen Not Included U59, build 744825  
Installed DLC context: Spaced Out (`EXPANSION1_ID`)

## Automated checks

- All 11 core, registry, KAnim-source, and localization-contract tests passed.
- `Release` build completed with 0 warnings and 0 errors.
- The Dev-install DLL SHA-256 matched the freshly built DLL byte for byte.
- The generated KAnim dump contains independent `isolockx`, `place`, and `ui`
  symbols. World and placement elements have Y translation `50`; the `ui`
  element remains centered at Y translation `0`.
- English, `zh`, and `zh_klei` translation files are present in both the Dev
  install and Workshop ZIP. The Chinese files contain all seven config-field
  translations, including `免费即时建造！`.
- The game loaded the final Dev-install DLL and animation content, then reached
  the main menu.
- The final `Player.log` contained `Loading MOD dll: IsolationLock.dll`,
  `[IsolationLock] 0.1.0 loaded`, and `-- MAIN MENU --`.
- No error, exception, missing-resource, invalid-resource, or Harmony failure
  associated with `IsolationLock` or `isolockx` was found in that run.

## Manual sandbox checks still required

The current Codex environment did not expose a Windows UI-control executor, so
the interactive sandbox scenarios in the README were not automated. Before a
public release, first confirm that the red/black overlay is centered in its
selected cell, its real artwork appears in the build menu, and all Isolation
Lock text is Chinese in a Chinese game. Then verify overlapping and drag
placement, instant zero-inventory construction/removal, Duplicant evacuation
and adjacent-work blocking, robot/auto-sweeper exclusions, unchanged
environmental simulation, underlying-object selection, and save/reload
behavior.
