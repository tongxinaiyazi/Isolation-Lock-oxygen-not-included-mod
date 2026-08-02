# Isolation Lock Final Alignment and Filter Localization Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Move the Isolation Lock world art to the exact logical cell and make its dedicated deconstruction filter follow ONI's active Chinese or English locale, then produce an audited workshop-ready package.

**Architecture:** Keep the building, registry, and custom deconstruction filter architecture unchanged. Correct the single source of world-animation transforms in SCML, register the exact `.NAME` and `.TOOLTIP` keys consumed by `ToolParameterMenu`, and let the existing PO overload flow choose the locale. Build and package only from repository sources so the tested DLL is byte-identical to the installed and zipped DLL.

**Tech Stack:** C# 10, .NET Standard 2.1, Harmony, ONI U59/build 744825 assemblies, SCML, kanimal-SE, PowerShell, console contract tests.

## Global Constraints

- Project root is `D:\SOFTWARE\项目\缺氧mod` on branch `feature/isolation-lock`.
- Keep version `0.1.0`, `minimumSupportedBuild: 744825`, and `APIVersion: 2`.
- Do not add PLib or bundle ONI, Harmony, Unity, test, debug, or development-tool assemblies.
- Preserve the dedicated Isolation Lock deconstruction filter, instant zero-cost placement/removal, overlap behavior, selection, access blocking, and unaffected non-Duplicant behavior.
- Only `off`, `on`, and `place` move; `ui` stays centered so the build-menu icon does not move.
- Use test-first changes and observe each regression test fail for the intended reason before production edits.
- Do not publish to Steam; prepare and validate `dist/IsolationLock.zip` and release notes only.

---

### Task 1: Correct the remaining world-animation offset

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`
- Modify: `assets/source/isolockx.scml`
- Regenerate: `assets/generated/isolockx.png`
- Regenerate: `assets/generated/isolockx_build.bytes`
- Regenerate: `assets/generated/isolockx_anim.bytes`

**Interfaces:**
- Consumes: `AssetSourceHasIndependentSymbolsAndGridOffset()` and the independent `off`, `on`, `place`, and `ui` animations.
- Produces: SCML world Y `37.5`, KAnim world translate Y `-75`, and unchanged UI translate Y `0`.

- [ ] **Step 1: Change only the expected world Y coordinates in the asset contract test.**

```csharp
AssertAnimationObject(animations["off"], "0", "37.5");
AssertAnimationObject(animations["on"], "0", "37.5");
AssertAnimationObject(animations["place"], "1", "37.5");
AssertAnimationObject(animations["ui"], "2", "0");
```

- [ ] **Step 2: Run the test and verify the RED state.**

```powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
```

Expected: `Asset source has independent symbols and grid offset` fails with `Expected 37.5, got 25`; all unrelated tests pass.

- [ ] **Step 3: Change the three SCML world objects, leaving `ui` at zero.**

```xml
<object folder="0" file="0" x="0" y="37.5" angle="0"/>
<object folder="0" file="0" x="0" y="37.5" angle="0"/>
<object folder="0" file="1" x="0" y="37.5" angle="0"/>
<object folder="0" file="2" x="0" y="0" angle="0"/>
```

- [ ] **Step 4: Regenerate and repair the KAnim resources from the checked-in SCML.**

```powershell
$kanimCli = 'C:\Users\ASUS\AppData\Local\Temp\kanimal-src\kanimal-SE-master\kanimal-cli\bin\Release\net10.0\kanimal-cli.dll'
dotnet $kanimCli kanim -o .\assets\generated .\assets\source\isolockx.scml
.\tools\Fix-KAnimHeader.ps1 -AnimPath .\assets\generated\isolockx_anim.bytes -ElementCount 4 -FrameCount 4
```

Expected: the three generated files exist and `Fix-KAnimHeader.ps1` completes without error.

- [ ] **Step 5: Dump the generated KAnim and verify all four transforms.**

```powershell
$kanimCli = 'C:\Users\ASUS\AppData\Local\Temp\kanimal-src\kanimal-SE-master\kanimal-cli\bin\Release\net10.0\kanimal-cli.dll'
$dumpRoot = Join-Path $env:TEMP 'IsolationLock-KAnim-Final-Dump'
dotnet $kanimCli dump -o $dumpRoot .\assets\generated\isolockx.png .\assets\generated\isolockx_build.bytes .\assets\generated\isolockx_anim.bytes
Get-Content -LiteralPath (Join-Path $dumpRoot 'dump.log')
```

Expected: `off`, `on`, and `place` each report `translate 0 -75`; `ui` reports `translate 0 0` or the numerically equivalent `translate 0 -0`.

- [ ] **Step 6: Rerun the test suite and verify GREEN.**

```powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
```

Expected: all current tests pass.

- [ ] **Step 7: Commit the isolated alignment fix.**

```powershell
git add -- tests/IsolationLock.Tests/Program.cs assets/source/isolockx.scml assets/generated/isolockx.png assets/generated/isolockx_build.bytes assets/generated/isolockx_anim.bytes
git commit -m "fix: finish aligning isolation lock world art"
```

---

### Task 2: Register locale-aware deconstruction filter strings

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`
- Modify: `src/IsolationLock/IsolationLockConfig.cs`
- Modify: `src/IsolationLock/IsolationLockLocalization.cs`
- Modify: `mod/translations/en.po`
- Modify: `mod/translations/zh.po`
- Modify: `mod/translations/zh_klei.po`

**Interfaces:**
- Produces: `IsolationLockConfig.FilterTooltip : LocString`.
- Produces: global keys `STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.NAME` and `STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.TOOLTIP`.
- Consumes: ONI `ToolParameterMenu.PopulateMenu`, which looks up those exact keys after the current PO file overloads the `LocString` values.

- [ ] **Step 1: Register a new localization contract test in `Main`.**

```csharp
Run("Deconstruction filter uses localized ONI keys", DeconstructionFilterUsesLocalizedOniKeys);
```

Update the success message from `All 17 IsolationLock tests passed.` to `All 18 IsolationLock tests passed.`

- [ ] **Step 2: Add the failing source-and-PO contract test.**

```csharp
private static void DeconstructionFilterUsesLocalizedOniKeys()
{
    string config = File.ReadAllText(ProjectFile("src/IsolationLock/IsolationLockConfig.cs"));
    string localization = File.ReadAllText(ProjectFile("src/IsolationLock/IsolationLockLocalization.cs"));
    string english = File.ReadAllText(ProjectFile("mod/translations/en.po"));
    string chinese = File.ReadAllText(ProjectFile("mod/translations/zh.po"));
    string kleiChinese = File.ReadAllText(ProjectFile("mod/translations/zh_klei.po"));

    AssertContains("public static LocString FilterTooltip", config);
    AssertContains("STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.NAME", localization);
    AssertContains("STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.TOOLTIP", localization);
    AssertContains("IsolationLockConfig.FilterName", localization);
    AssertContains("IsolationLockConfig.FilterTooltip", localization);

    const string context = "IsolationLockMod.IsolationLockConfig.FilterTooltip";
    AssertContains($"msgctxt \"{context}\"", english);
    AssertContains("msgstr \"Deconstruct Isolation Locks only\"", english);
    AssertContains($"msgctxt \"{context}\"", chinese);
    AssertContains("msgstr \"仅拆除隔离锁\"", chinese);
    AssertContains($"msgctxt \"{context}\"", kleiChinese);
    AssertContains("msgstr \"仅拆除隔离锁\"", kleiChinese);
}
```

- [ ] **Step 3: Run the test and verify the RED state.**

```powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
```

Expected: the new test fails first because `FilterTooltip` and the suffixed ONI keys do not exist; the test runner reports 1 failure.

- [ ] **Step 4: Add the default English tooltip to the config.**

```csharp
public static LocString FilterName = "Isolation Lock";
public static LocString FilterTooltip = "Deconstruct Isolation Locks only";
```

- [ ] **Step 5: Replace the incorrect parent-key registration with the two exact ONI keys.**

```csharp
global::Strings.Add(
    "STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.NAME",
    IsolationLockConfig.FilterName);
global::Strings.Add(
    "STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.TOOLTIP",
    IsolationLockConfig.FilterTooltip);
```

- [ ] **Step 6: Append the tooltip context to `en.po`.**

```po
#. IsolationLockMod.IsolationLockConfig.FilterTooltip
msgctxt "IsolationLockMod.IsolationLockConfig.FilterTooltip"
msgid "Deconstruct Isolation Locks only"
msgstr "Deconstruct Isolation Locks only"
```

- [ ] **Step 7: Append the tooltip context to both `zh.po` and `zh_klei.po`.**

```po
#. IsolationLockMod.IsolationLockConfig.FilterTooltip
msgctxt "IsolationLockMod.IsolationLockConfig.FilterTooltip"
msgid "Deconstruct Isolation Locks only"
msgstr "仅拆除隔离锁"
```

- [ ] **Step 8: Rerun all tests and verify GREEN.**

```powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
```

Expected: `All 18 IsolationLock tests passed.`

- [ ] **Step 9: Commit the localization fix.**

```powershell
git add -- tests/IsolationLock.Tests/Program.cs src/IsolationLock/IsolationLockConfig.cs src/IsolationLock/IsolationLockLocalization.cs mod/translations/en.po mod/translations/zh.po mod/translations/zh_klei.po
git commit -m "fix: localize isolation lock deconstruction filter"
```

---

### Task 3: Build, audit, install, and smoke-test the publishable package

**Files:**
- Modify: `docs/RELEASE_NOTES_0.1.0.md`
- Modify: `docs/SMOKE_TEST_2026-08-01.md`
- Regenerate: `dist/IsolationLock.zip`
- Regenerate: `build/package/IsolationLock/**`
- Install: `C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock\**`

**Interfaces:**
- Consumes: `tools/Build-Package.ps1 -Install` and the two committed fixes.
- Produces: one workshop-ready ZIP whose DLL is byte-identical to Release output and the installed development copy.

- [ ] **Step 1: Add release-note bullets describing the final visible fixes in both languages.**

Chinese bullets:

```markdown
- 隔离锁贴图与逻辑格精确对齐，放置预览和菜单图标保持一致。
- 独立拆除筛选会随游戏语言显示中文或英文名称及提示。
```

English bullets:

```markdown
- Aligns Isolation Lock world art exactly with its logical cell while keeping placement preview and menu icon consistent.
- Localizes the dedicated deconstruction filter name and tooltip according to the active game language.
```

- [ ] **Step 2: Run the complete Release build, package, and safe Dev installation.**

```powershell
powershell -ExecutionPolicy Bypass -File .\tools\Build-Package.ps1 -Install
```

Expected: `All 18 IsolationLock tests passed.`, build reports 0 warnings and 0 errors, the script prints `Verified: no game or runtime assemblies are bundled.`, and reports both installed and package paths.

- [ ] **Step 3: Audit ZIP entries and reject development-only or forbidden files.**

```powershell
Add-Type -AssemblyName System.IO.Compression.FileSystem
$zipPath = (Resolve-Path .\dist\IsolationLock.zip).Path
$archive = [IO.Compression.ZipFile]::OpenRead($zipPath)
try {
    $entries = $archive.Entries | ForEach-Object FullName
    $entries | Sort-Object
    $forbidden = $entries | Where-Object {
        $_ -match '(^|/)(0Harmony|Assembly-CSharp|UnityEngine[^/]*)\.dll$' -or
        $_ -match '\.(pdb|cs|csproj|slnx|tmp)$' -or
        $_ -match '(^|/)(tests|tools|obj|bin)/'
    }
    if ($forbidden) { throw "Forbidden package entries: $($forbidden -join ', ')" }
    foreach ($required in @('IsolationLock.dll','mod.yaml','mod_info.yaml','README.md','LICENSE','translations/en.po','translations/zh.po','translations/zh_klei.po','anim/assets/isolockx/isolockx_anim.bytes','anim/assets/isolockx/isolockx_build.bytes','anim/assets/isolockx/isolockx.png')) {
        if ($entries -notcontains $required) { throw "Missing package entry: $required" }
    }
}
finally {
    $archive.Dispose()
}
```

Expected: every required entry is present and `$forbidden` is empty.

- [ ] **Step 4: Compare the Release, staged, installed, and ZIP-contained DLL hashes.**

```powershell
$releaseDll = '.\src\IsolationLock\bin\Release\netstandard2.1\IsolationLock.dll'
$stageDll = '.\build\package\IsolationLock\IsolationLock.dll'
$installDll = 'C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock\IsolationLock.dll'
$extractRoot = Join-Path $env:TEMP 'IsolationLock-Publish-Audit'
if (Test-Path -LiteralPath $extractRoot) { Remove-Item -LiteralPath $extractRoot -Recurse -Force }
Expand-Archive -LiteralPath '.\dist\IsolationLock.zip' -DestinationPath $extractRoot
$hashes = @($releaseDll, $stageDll, $installDll, (Join-Path $extractRoot 'IsolationLock.dll')) | ForEach-Object { (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash }
if (($hashes | Select-Object -Unique).Count -ne 1) { throw "DLL hashes do not match: $($hashes -join ', ')" }
$hashes[0]
```

Expected: exactly one unique SHA-256 value.

- [ ] **Step 5: Audit metadata and packaged text for release invariants and local-machine paths.**

```powershell
rg -n "minimumSupportedBuild|APIVersion|version" .\mod\mod.yaml .\mod\mod_info.yaml
rg -n "D:\\SOFTWARE|C:\\Users\\ASUS|AppData\\Local\\Temp" .\build\package\IsolationLock
```

Expected: metadata shows build `744825`, API `2`, version `0.1.0`; the local-path search returns no matches.

- [ ] **Step 6: Start ONI, reach the main menu, close it, and inspect `Player.log`.**

Use the installed Steam game executable and the existing development mod. After reaching the main menu, close the game normally, then run:

```powershell
$playerLog = 'C:\Users\ASUS\AppData\LocalLow\Klei\Oxygen Not Included\Player.log'
rg -n "Loading MOD dll: IsolationLock.dll|\[IsolationLock\] 0.1.0 loaded|-- MAIN MENU --|IsolationLock.*(ERROR|Exception)|Harmony.*IsolationLock|MISSING.STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK" $playerLog
```

Expected: load, version, and main-menu markers exist; there are no Isolation Lock errors and no missing filter strings.

- [ ] **Step 7: Update the smoke-test evidence with the current commit, package hash, DLL hash, test count, KAnim transforms, and log observations.**

Record only values obtained in this run. State explicitly that final in-save pixel alignment and both locale presentations require game UI observation; do not claim them from compilation alone.

- [ ] **Step 8: Perform final repository verification.**

```powershell
git diff --check
git status --short
git log -5 --oneline
```

Expected: no whitespace errors; only intentional documentation/package changes remain before the final commit.

- [ ] **Step 9: Commit release evidence and generated package.**

```powershell
git add -- docs/RELEASE_NOTES_0.1.0.md docs/SMOKE_TEST_2026-08-01.md dist/IsolationLock.zip
git commit -m "release: refresh publishable isolation lock package"
```

- [ ] **Step 10: Report the remaining manual workshop checks.**

Before public upload, verify in a sandbox save that the sprite aligns with all four grid edges, Chinese shows “隔离锁” and “仅拆除隔离锁”, English shows “Isolation Lock” and its English tooltip, and the filter removes only Isolation Locks. Do not perform a public Steam Workshop upload.
