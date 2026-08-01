# Isolation Lock visual and localization fixes

Date: 2026-08-02

## Goal

Correct the half-cell vertical offset of the Isolation Lock overlay, replace the
missing build-menu icon with the actual red/black Isolation Lock artwork, and
make every Isolation Lock string Chinese when ONI is running in Chinese while
retaining English for English-language players.

## Evidence and root causes

- In-world screenshots show each overlay centered on a horizontal grid line
  instead of inside its selected cell. The current SCML uses the same centered
  source origin for both world and UI rendering and needs a half-cell upward
  world offset.
- The current KAnim contains an animation named `ui`, but its build file exposes
  only one symbol named `isolockx`. ONI's build menu expects a distinct symbol
  named `ui`, so it falls back to the question-mark icon.
- Chinese PO files exist, but the nested `STRINGS` registration path does not
  replace the building strings shown by the game. Scaffolds instead translates
  `LocString` fields on its config class and explicitly registers the building
  name, description, and effect.

## Selected design

Follow the Scaffolds resource and localization conventions without adding PLib.

### KAnim structure

- Keep the existing original red/black Isolation Lock artwork.
- Provide separate source symbols for world rendering, placement rendering, and
  menu rendering: `isolockx`, `place`, and `ui`.
- `off` and `on` use the world symbol. `place` uses the placement symbol. `ui`
  uses the `ui` symbol so ONI can resolve a real menu icon.
- Apply a 50-KAnim-unit (half-cell) upward offset only to the world and
  placement animations. Because kanimal-SE doubles SCML translations and
  inverts Y, this is represented as `y="-25"` in SCML. Keep the `ui` animation
  independently centered.
- Regenerate and validate `isolockx_build.bytes`, `isolockx_anim.bytes`, and the
  atlas. The dump must contain a `ui` symbol and the expected animation names.

### Localization structure

- Move display name, description, effect, instant-build hover text, removal
  text, and deconstruction-filter text to `LocString` fields associated with
  `IsolationLockConfig`, matching the Scaffolds pattern.
- Load `<mod root>/translations/<locale.Code>.po` before explicitly adding the
  building strings to ONI's global string table.
- Keep `zh.po` and `zh_klei.po` as complete Simplified Chinese translations.
- Keep `en.po` and English defaults for English-language players.
- Replace the material hover text with a translated zero-cost message so no
  placeholder material text remains.

### Tests and verification

- Add an automated asset-contract test that initially fails against the current
  KAnim source because no independent `ui` symbol exists and the world offset is
  wrong.
- Add localization-contract tests for complete Chinese strings and required
  translation keys.
- Regenerate assets, then run all core and contract tests.
- Build Release with zero warnings/errors, rebuild the Workshop ZIP, and install
  the result to the Dev Mod directory.
- Dump the generated KAnim and verify the `ui` symbol and world/UI animation
  separation.
- Start ONI and verify the final DLL, localization, and KAnim load without
  Isolation Lock errors. Grid alignment and menu appearance require a final
  in-save visual check.

## Non-goals

- No gameplay-rule changes.
- No PLib dependency.
- No replacement of the existing red/black visual design.
- No public Steam Workshop upload.
