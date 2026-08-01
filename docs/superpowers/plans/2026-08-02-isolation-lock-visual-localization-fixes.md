# Isolation Lock Visual and Localization Fixes Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Align the Isolation Lock with its selected grid cell, show its real red/black artwork in the build menu, and display complete Chinese text in a Chinese ONI installation.

**Architecture:** Restructure the SCML/KAnim source to expose separate world, placement, and `ui` symbols as Scaffolds does. Replace the nested string table with Scaffolds-style `LocString` fields on `IsolationLockConfig`, load the active locale PO, and explicitly register ONI's global building/filter keys.

**Tech Stack:** C# 10, .NET Standard 2.1, Harmony 2, ONI U59/build 744825 assemblies, PowerShell, SCML, kanimal-SE.

## Global Constraints

- Project root is `D:\SOFTWARE\项目\缺氧mod`.
- Work remains on `feature/isolation-lock`.
- Target framework remains `netstandard2.1` and no PLib dependency is added.
- Keep the original red/black Isolation Lock artwork.
- Chinese ONI uses complete Simplified Chinese strings; English ONI remains English.
- Do not change gameplay isolation rules or publish to Steam Workshop.

---

### Task 1: Add the failing KAnim source contract test

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`

**Interfaces:**
- Consumes: repository files located by walking upward from `AppContext.BaseDirectory` to `IsolationLock.slnx`.
- Produces: `ProjectFile(string relativePath)` and `AssetSourceHasIndependentSymbolsAndGridOffset()`.

- [ ] **Step 1: Add the failing asset test**

Add `using System.Xml.Linq;`, register the test after the snapshot test, update the expected count from 9 to 10, and add:

~~~csharp
private static void AssetSourceHasIndependentSymbolsAndGridOffset()
{
    XDocument document = XDocument.Load(ProjectFile("assets/source/isolockx.scml"));
    Dictionary<string, string> files = document
        .Descendants("file")
        .ToDictionary(
            file => (string)file.Attribute("id")!,
            file => (string)file.Attribute("name")!);

    AssertEqual("isolockx_0.png", files["0"]);
    AssertEqual("place_0.png", files["1"]);
    AssertEqual("ui_0.png", files["2"]);

    Dictionary<string, XElement> animations = document
        .Descendants("animation")
        .ToDictionary(animation => (string)animation.Attribute("name")!);
    AssertAnimationObject(animations["off"], "0", "-25");
    AssertAnimationObject(animations["on"], "0", "-25");
    AssertAnimationObject(animations["place"], "1", "-25");
    AssertAnimationObject(animations["ui"], "2", "0");
}

private static void AssertAnimationObject(XElement animation, string fileId, string y)
{
    XElement element = animation.Descendants("object").Single();
    AssertEqual(fileId, (string)element.Attribute("file")!);
    AssertEqual(y, (string)element.Attribute("y")!);
}

private static string ProjectFile(string relativePath)
{
    DirectoryInfo? directory = new DirectoryInfo(AppContext.BaseDirectory);
    while (directory != null)
    {
        if (File.Exists(Path.Combine(directory.FullName, "IsolationLock.slnx")))
            return Path.Combine(directory.FullName, relativePath);
        directory = directory.Parent;
    }

    throw new DirectoryNotFoundException("Could not locate IsolationLock.slnx");
}
~~~

- [ ] **Step 2: Run the test and verify RED**

Run:

~~~powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
~~~

Expected: the new test fails because file IDs `1` and `2` do not exist and the current world object has `y="0"`.

- [ ] **Step 3: Commit the failing test**

~~~powershell
git add tests\IsolationLock.Tests\Program.cs
git commit -m "test: reproduce isolation lock asset defects"
~~~

### Task 2: Rebuild the KAnim with aligned world and real UI symbols

**Files:**
- Modify: `assets/source/isolockx.scml`
- Create: `assets/source/place_0.png`
- Create: `assets/source/ui_0.png`
- Modify: `assets/generated/isolockx.png`
- Modify: `assets/generated/isolockx_build.bytes`
- Modify: `assets/generated/isolockx_anim.bytes`

**Interfaces:**
- Consumes: `tools/New-IsolationLockSprite.ps1`, `tools/Fix-KAnimHeader.ps1`, and the kanimal-SE CLI.
- Produces: KAnim symbols `isolockx`, `place`, and `ui`; animations `off`, `on`, `place`, and `ui`.

- [ ] **Step 1: Generate identical actual-style source sprites**

~~~powershell
.\tools\New-IsolationLockSprite.ps1 -OutputPath .\assets\source\place_0.png
.\tools\New-IsolationLockSprite.ps1 -OutputPath .\assets\source\ui_0.png
~~~

- [ ] **Step 2: Replace the SCML source with three explicit symbols**

Replace the file with:

~~~xml
<?xml version="1.0" encoding="UTF-8"?>
<spriter_data scml_version="1.0" generator="IsolationLock" generator_version="0.1.0">
  <folder id="0">
    <file id="0" name="isolockx_0.png" width="100" height="100" pivot_x="0.5" pivot_y="0.5"/>
    <file id="1" name="place_0.png" width="100" height="100" pivot_x="0.5" pivot_y="0.5"/>
    <file id="2" name="ui_0.png" width="100" height="100" pivot_x="0.5" pivot_y="0.5"/>
  </folder>
  <entity id="0" name="isolockx">
    <animation id="0" name="off" length="1000" interval="1000">
      <mainline><key id="0"><object_ref id="0" timeline="0" key="0" z_index="0"/></key></mainline>
      <timeline id="0" name="isolockx"><key id="0" spin="0"><object folder="0" file="0" x="0" y="-25" angle="0"/></key></timeline>
    </animation>
    <animation id="1" name="on" length="1000" interval="1000">
      <mainline><key id="0"><object_ref id="0" timeline="0" key="0" z_index="0"/></key></mainline>
      <timeline id="0" name="isolockx"><key id="0" spin="0"><object folder="0" file="0" x="0" y="-25" angle="0"/></key></timeline>
    </animation>
    <animation id="2" name="place" length="1000" interval="1000">
      <mainline><key id="0"><object_ref id="0" timeline="0" key="0" z_index="0" a="0.65"/></key></mainline>
      <timeline id="0" name="place"><key id="0" spin="0"><object folder="0" file="1" x="0" y="-25" angle="0"/></key></timeline>
    </animation>
    <animation id="3" name="ui" length="1000" interval="1000">
      <mainline><key id="0"><object_ref id="0" timeline="0" key="0" z_index="0"/></key></mainline>
      <timeline id="0" name="ui"><key id="0" spin="0"><object folder="0" file="2" x="0" y="0" angle="0"/></key></timeline>
    </animation>
  </entity>
</spriter_data>
~~~

The SCML `y="-25"` becomes a +50 KAnim Y translation because kanimal-SE doubles translations and inverts Y. The `ui` object remains centered at zero.

- [ ] **Step 3: Run the contract test and verify GREEN**

~~~powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
~~~

Expected: all 10 tests pass.

- [ ] **Step 4: Regenerate and repair the KAnim binaries**

~~~powershell
$cli = 'C:\Users\ASUS\AppData\Local\Temp\kanimal-src\kanimal-SE-master\kanimal-cli\bin\Release\net10.0\kanimal-cli.dll'
dotnet $cli kanim -o .\assets\generated .\assets\source\isolockx.scml
.\tools\Fix-KAnimHeader.ps1 -AnimPath .\assets\generated\isolockx_anim.bytes -ElementCount 4 -FrameCount 4
~~~

- [ ] **Step 5: Dump and inspect the generated KAnim**

~~~powershell
$dump = "$env:TEMP\IsolationLock-KAnim-Dump"
dotnet $cli dump -o $dump .\assets\generated\isolockx.png .\assets\generated\isolockx_build.bytes .\assets\generated\isolockx_anim.bytes
Get-Content "$dump\dump.log"
~~~

Expected: build symbols include `isolockx`, `place`, and `ui`; animations include `off`, `on`, `place`, and `ui`; `off`, `on`, and `place` have element translation Y `50`, while `ui` has translation Y `0`.

- [ ] **Step 6: Commit the resource fix**

~~~powershell
git add assets\source assets\generated
git commit -m "fix: align isolation lock art and add menu icon"
~~~

### Task 3: Add the failing localization contract test

**Files:**
- Modify: `tests/IsolationLock.Tests/Program.cs`

**Interfaces:**
- Consumes: `ProjectFile(string relativePath)` from Task 1.
- Produces: `ChineseLocalizationMatchesConfigContract()`.

- [ ] **Step 1: Add the failing translation-key test**

Register the test and update the total from 10 to 11. Add:

~~~csharp
private static void ChineseLocalizationMatchesConfigContract()
{
    string chinese = File.ReadAllText(ProjectFile("mod/translations/zh.po"));
    var expected = new Dictionary<string, string>
    {
        ["IsolationLockMod.IsolationLockConfig.DisplayName"] = "隔离锁",
        ["IsolationLockMod.IsolationLockConfig.Description"] = "一道可见边界，用于禁止复制人进入指定格。",
        ["IsolationLockMod.IsolationLockConfig.Effect"] = "立即放置一个零成本的单格禁入区。普通和仿生复制人无法进入或在其中工作；机器、小动物、管线和环境模拟保持正常。",
        ["IsolationLockMod.IsolationLockConfig.FreeInstantBuild"] = "免费即时建造！",
        ["IsolationLockMod.IsolationLockConfig.RemoveName"] = "移除隔离锁",
        ["IsolationLockMod.IsolationLockConfig.RemoveTooltip"] = "立即移除此隔离锁",
        ["IsolationLockMod.IsolationLockConfig.FilterName"] = "隔离锁"
    };

    foreach ((string context, string translation) in expected)
    {
        AssertContains($"msgctxt \"{context}\"", chinese);
        AssertContains($"msgstr \"{translation}\"", chinese);
    }
    AssertFalse(chinese.Contains("IsolationLockMod.STRINGS", StringComparison.Ordinal));
}

private static void AssertContains(string expected, string actual)
{
    if (!actual.Contains(expected, StringComparison.Ordinal))
        throw new InvalidOperationException($"Expected text was missing: {expected}");
}
~~~

- [ ] **Step 2: Run the test and verify RED**

~~~powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
~~~

Expected: the new test fails because current PO contexts use `IsolationLockMod.STRINGS...` and contain no instant-build translation.

- [ ] **Step 3: Commit the failing test**

~~~powershell
git add tests\IsolationLock.Tests\Program.cs
git commit -m "test: reproduce isolation lock localization defect"
~~~

### Task 4: Implement Scaffolds-style localization and zero-cost hover text

**Files:**
- Modify: `src/IsolationLock/IsolationLockConfig.cs`
- Create: `src/IsolationLock/IsolationLockLocalization.cs`
- Modify: `src/IsolationLock/BuildingPatches.cs`
- Modify: `src/IsolationLock/InstantIsolationLockDeconstructable.cs`
- Delete: `src/IsolationLock/Strings.cs`
- Modify: `mod/translations/en.po`
- Modify: `mod/translations/zh.po`
- Modify: `mod/translations/zh_klei.po`

**Interfaces:**
- Produces: `IsolationLockConfig.DisplayName`, `Description`, `Effect`, `FreeInstantBuild`, `RemoveName`, `RemoveTooltip`, and `FilterName` as `LocString` fields.
- Produces: `IsolationLockLocalization.Register()` for locale loading and global ONI string registration.

- [ ] **Step 1: Add Scaffolds-style LocString fields to `IsolationLockConfig`**

~~~csharp
public static LocString DisplayName = "Isolation Lock";
public static LocString Description = "A visible boundary that reserves a cell from Duplicant access.";
public static LocString Effect = "Immediately places a zero-cost one-cell exclusion zone. Duplicants and Bionic Duplicants cannot enter or work inside it, while machines, critters, conduits and simulation continue normally.";
public static LocString FreeInstantBuild = "Free instant build!";
public static LocString RemoveName = "Remove Isolation Lock";
public static LocString RemoveTooltip = "Instantly remove this Isolation Lock";
public static LocString FilterName = "Isolation Lock";
~~~

- [ ] **Step 2: Implement `IsolationLockLocalization.Register()`**

Create `IsolationLockLocalization.cs` with:

~~~csharp
using System;
using System.IO;
using System.Reflection;

namespace IsolationLockMod
{
    internal static class IsolationLockLocalization
    {
        private const string PrefabRoot =
            "STRINGS.BUILDINGS.PREFABS.ISOLATIONLOCKBUILDING.";

        internal static void Register()
        {
            Localization.RegisterForTranslation(typeof(IsolationLockConfig));
            LoadCurrentTranslation();
            LocString.CreateLocStringKeys(typeof(IsolationLockConfig), null);

            global::Strings.Add(
                PrefabRoot + "NAME",
                global::STRINGS.UI.FormatAsLink(
                    IsolationLockConfig.DisplayName,
                    IsolationLockConfig.Id));
            global::Strings.Add(
                PrefabRoot + "DESC",
                IsolationLockConfig.Description);
            global::Strings.Add(
                PrefabRoot + "EFFECT",
                IsolationLockConfig.Effect);
            global::Strings.Add(
                "STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK",
                IsolationLockConfig.FilterName);
        }

        private static void LoadCurrentTranslation()
        {
            Localization.Locale locale = Localization.GetLocale();
            if (locale == null || string.IsNullOrEmpty(locale.Code))
                return;

            string assemblyDirectory =
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrEmpty(assemblyDirectory))
                return;

            int archivedIndex = assemblyDirectory.IndexOf(
                "archived_versions",
                StringComparison.OrdinalIgnoreCase);
            if (archivedIndex >= 0)
            {
                assemblyDirectory = assemblyDirectory
                    .Substring(0, archivedIndex)
                    .TrimEnd(
                        Path.DirectorySeparatorChar,
                        Path.AltDirectorySeparatorChar);
            }

            string path = Path.Combine(
                assemblyDirectory,
                "translations",
                locale.Code + ".po");
            if (File.Exists(path))
            {
                Localization.OverloadStrings(
                    Localization.LoadStringsFile(path, false));
            }
        }
    }
}
~~~

- [ ] **Step 3: Register localization before adding the building to the menu**

Replace the old nested-string registration and loader in `GeneratedBuildingsLoadGeneratedBuildingsPatch.Prefix()` with:

~~~csharp
IsolationLockLocalization.Register();
ModUtil.AddBuildingToPlanScreen(
    "Base",
    IsolationLockConfig.Id,
    "ladders",
    "Ladder",
    ModUtil.BuildingOrdering.After);
~~~

- [ ] **Step 4: Replace the zero-cost material hover text**

Add this patch to `BuildingPatches.cs`:

~~~csharp
[HarmonyPatch(
    typeof(ResourceRemainingDisplayScreen),
    nameof(ResourceRemainingDisplayScreen.GetString))]
internal static class ResourceRemainingDisplayScreenGetStringPatch
{
    private static void Postfix(ref string __result)
    {
        BuildTool buildTool = BuildTool.Instance;
        if (buildTool == null)
            return;

        BuildToolHoverTextCard hoverCard =
            buildTool.GetComponent<BuildToolHoverTextCard>();
        BuildingDef def = hoverCard == null ? null : hoverCard.currentDef;
        if (def != null && def.name == IsolationLockConfig.Id)
            __result = IsolationLockConfig.FreeInstantBuild;
    }
}
~~~

The guards leave all other build recipes unchanged.

- [ ] **Step 5: Replace direct nested-string references**

In `InstantIsolationLockDeconstructable.RefreshUserMenu()`, replace the two nested-string arguments with:

~~~csharp
IsolationLockConfig.RemoveName,
Remove,
global::Action.NumActions,
null,
null,
null,
IsolationLockConfig.RemoveTooltip
~~~

Delete `Strings.cs` and verify removal with:

~~~powershell
rg -n "IsolationLockMod\.STRINGS|STRINGS\.UI\.USERMENUACTIONS" src\IsolationLock mod\translations
~~~

Expected: no old nested-string reference remains.

- [ ] **Step 6: Rewrite all three PO files with config-field contexts**

Use the seven exact contexts from Task 3. `zh.po` and `zh_klei.po` receive the complete Chinese values; `en.po` keeps the corresponding English values. Preserve UTF-8 encoding and valid gettext headers.

- [ ] **Step 7: Run tests and build**

~~~powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
dotnet build .\IsolationLock.slnx -c Release --no-restore
~~~

Expected: all 11 tests pass; build completes with 0 warnings and 0 errors.

- [ ] **Step 8: Commit the localization fix**

~~~powershell
git add src\IsolationLock mod\translations tests\IsolationLock.Tests\Program.cs
git commit -m "fix: localize isolation lock UI"
~~~

### Task 5: Package, install, and smoke-test the fixed Mod

**Files:**
- Modify: `docs/SMOKE_TEST_2026-08-01.md`
- Output: `dist/IsolationLock.zip`
- Install: `C:\Users\ASUS\Documents\Klei\OxygenNotIncluded\mods\Dev\IsolationLock`

**Interfaces:**
- Consumes: fixed Release DLL, generated KAnim, and translations.
- Produces: installed Dev Mod and Workshop-ready ZIP.

- [ ] **Step 1: Build, package, and install**

~~~powershell
.\tools\Build-Package.ps1 -Install
~~~

Expected: 11 tests pass, Release build has 0 warnings/errors, forbidden dependency check passes, and package/install paths are printed.

- [ ] **Step 2: Verify installed files match the build/package**

Compare SHA-256 for the built and installed DLL. Inspect the ZIP and confirm it contains the translations, KAnim atlas/build/anim files, preview, README, license, and only the Mod DLL.

- [ ] **Step 3: Launch ONI and inspect `Player.log`**

Launch `E:\steam\steamapps\common\OxygenNotIncluded\OxygenNotIncluded.exe`, wait until `-- MAIN MENU --` appears, close normally, then search `Player.log` for `IsolationLock`, `isolockx`, `Harmony`, `ERROR`, and `Exception`.

Expected: `[IsolationLock] 0.1.0 loaded`, animation content loaded, main menu reached, and zero Isolation Lock-specific errors.

- [ ] **Step 4: Update the smoke-test record**

Document the 11-test result, KAnim symbol/offset validation, final game-load result, and the remaining requirement for an in-save visual confirmation of alignment, icon, and Chinese text.

- [ ] **Step 5: Commit verification documentation**

~~~powershell
git add docs\SMOKE_TEST_2026-08-01.md
git commit -m "docs: record visual fix verification"
~~~

- [ ] **Step 6: Final verification**

~~~powershell
dotnet run --project .\tests\IsolationLock.Tests\IsolationLock.Tests.csproj -c Release
dotnet build .\IsolationLock.slnx -c Release --no-restore
git diff --check
git status --short --branch
~~~

Expected: all 11 tests pass, build has 0 warnings/errors, no whitespace errors, and the feature branch is clean.
