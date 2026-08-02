using System.Collections.Concurrent;
using System.Xml.Linq;
using IsolationLockMod.Core;

namespace IsolationLockMod.Tests;

internal static class Program
{
    private static int failures;

    private static int Main()
    {
        Run("Duplicant cannot enter a locked cell", DuplicantCannotEnterLockedCell);
        Run("Duplicant can leave a locked cell", DuplicantCanLeaveLockedCell);
        Run("Duplicant can continue escaping through a locked area", DuplicantCanContinueEscapingThroughLockedArea);
        Run("Non-duplicant can enter a locked cell", NonDuplicantCanEnterLockedCell);
        Run("Unlocked traversal remains allowed", UnlockedTraversalRemainsAllowed);
        Run("Duplicant cannot use a target in a locked cell", DuplicantCannotUseLockedTarget);
        Run("Non-duplicant can use a target in a locked cell", NonDuplicantCanUseLockedTarget);
        Run("Duplicant can use an unlocked target", DuplicantCanUseUnlockedTarget);
        Run("Footprint intersection detects any locked cell", FootprintIntersectionDetectsAnyLockedCell);
        Run("Duplicate registration is reference counted", DuplicateRegistrationIsReferenceCounted);
        Run("Snapshot is sorted and independent", SnapshotIsSortedAndIndependent);
        Run("Asset source has independent symbols and grid offset", AssetSourceHasIndependentSymbolsAndGridOffset);
        Run("Building remains selectable", BuildingRemainsSelectable);
        Run("Food access covers edible candidates and active eating chores", FoodAccessCoversCandidatesAndActiveEatingChores);
        Run("Active binge eating targets are stopped", ActiveBingeEatingTargetsAreStopped);
        Run("Chinese localization matches config contract", ChineseLocalizationMatchesConfigContract);
        Run("Deconstruction filter uses localized ONI keys", DeconstructionFilterUsesLocalizedOniKeys);
        Run("Concurrent readers see valid snapshots", ConcurrentReadersSeeValidSnapshots);

        Console.WriteLine(failures == 0
            ? "All 18 IsolationLock tests passed."
            : $"{failures} IsolationLock core test(s) failed.");
        return failures == 0 ? 0 : 1;
    }

    private static void DuplicantCannotEnterLockedCell()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        AssertFalse(IsolationRules.CanTraverse(true, 41, 42, locks.Contains));
    }

    private static void DuplicantCanLeaveLockedCell()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        AssertTrue(IsolationRules.CanTraverse(true, 42, 43, locks.Contains));
    }

    private static void DuplicantCanContinueEscapingThroughLockedArea()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        locks.Register(43);
        AssertTrue(IsolationRules.CanTraverse(true, 42, 43, locks.Contains));
    }

    private static void NonDuplicantCanEnterLockedCell()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        AssertTrue(IsolationRules.CanTraverse(false, 41, 42, locks.Contains));
    }

    private static void UnlockedTraversalRemainsAllowed()
    {
        var locks = new LockCellSet();
        AssertTrue(IsolationRules.CanTraverse(true, 41, 42, locks.Contains));
    }

    private static void DuplicantCannotUseLockedTarget()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        AssertFalse(IsolationRules.CanUseTarget(true, 42, locks.Contains));
    }

    private static void NonDuplicantCanUseLockedTarget()
    {
        var locks = new LockCellSet();
        locks.Register(42);
        AssertTrue(IsolationRules.CanUseTarget(false, 42, locks.Contains));
    }

    private static void DuplicantCanUseUnlockedTarget()
    {
        var locks = new LockCellSet();
        AssertTrue(IsolationRules.CanUseTarget(true, 42, locks.Contains));
    }

    private static void FootprintIntersectionDetectsAnyLockedCell()
    {
        var locks = new LockCellSet();
        locks.Register(12);
        AssertTrue(IsolationRules.IntersectsLockedCells(new[] { 10, 11, 12, 13 }, locks.Contains));
        AssertFalse(IsolationRules.IntersectsLockedCells(new[] { 20, 21 }, locks.Contains));
    }

    private static void DuplicateRegistrationIsReferenceCounted()
    {
        var locks = new LockCellSet();
        locks.Register(7);
        locks.Register(7);
        locks.Unregister(7);
        AssertTrue(locks.Contains(7));
        locks.Unregister(7);
        AssertFalse(locks.Contains(7));
        AssertEqual(0, locks.Count);
    }

    private static void SnapshotIsSortedAndIndependent()
    {
        var locks = new LockCellSet();
        locks.Register(9);
        locks.Register(2);
        locks.Register(7);

        int[] snapshot = locks.CopySnapshot();
        AssertEqual(2, snapshot[0]);
        AssertEqual(7, snapshot[1]);
        AssertEqual(9, snapshot[2]);

        snapshot[0] = 999;
        AssertTrue(locks.Contains(2));
        AssertFalse(locks.Contains(999));
    }

    private static void AssetSourceHasIndependentSymbolsAndGridOffset()
    {
        XDocument document = XDocument.Load(ProjectFile("assets/source/isolockx.scml"));
        Dictionary<string, string> files = document
            .Descendants("file")
            .ToDictionary(
                file => (string)file.Attribute("id")!,
                file => (string)file.Attribute("name")!);

        AssertEqual("isolockx_0.png", files["0"]);
        AssertEqual("place_0.png", files.GetValueOrDefault("1", "<missing>"));
        AssertEqual("ui_0.png", files.GetValueOrDefault("2", "<missing>"));

        Dictionary<string, XElement> animations = document
            .Descendants("animation")
            .ToDictionary(animation => (string)animation.Attribute("name")!);
        AssertAnimationObject(animations["off"], "0", "37.5");
        AssertAnimationObject(animations["on"], "0", "37.5");
        AssertAnimationObject(animations["place"], "1", "37.5");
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

    private static void BuildingRemainsSelectable()
    {
        string config = File.ReadAllText(ProjectFile("src/IsolationLock/IsolationLockConfig.cs"));
        AssertFalse(config.Contains("IsSelectable = false", StringComparison.Ordinal));
    }

    private static void FoodAccessCoversCandidatesAndActiveEatingChores()
    {
        string workPatches = File.ReadAllText(ProjectFile("src/IsolationLock/WorkPatches.cs"));
        string registry = File.ReadAllText(ProjectFile("src/IsolationLock/IsolationLockRegistry.cs"));

        AssertContains("nameof(FetchManager.IsFetchablePickup_Exclude)", workPatches);
        AssertContains("typeof(Tag[])", workPatches);
        AssertContains("destination.GetComponent<MinionIdentity>()", workPatches);
        AssertContains("chore is EatChore", registry);
        AssertContains("GetSMI<RationMonitor.Instance>()", registry);
    }

    private static void ActiveBingeEatingTargetsAreStopped()
    {
        string registry = File.ReadAllText(ProjectFile("src/IsolationLock/IsolationLockRegistry.cs"));
        AssertContains("chore is BingeEatChore", registry);
    }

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

    private static void AssertContains(string expected, string actual)
    {
        if (!actual.Contains(expected, StringComparison.Ordinal))
            throw new InvalidOperationException($"Expected text was missing: {expected}");
    }

    private static void ConcurrentReadersSeeValidSnapshots()
    {
        var locks = new LockCellSet();
        var errors = new ConcurrentQueue<string>();
        Parallel.For(0, 2_000, i =>
        {
            int cell = i % 17;
            locks.Register(cell);
            if (!locks.Contains(cell))
                errors.Enqueue($"Registered cell {cell} was missing");
            locks.Unregister(cell);
            _ = locks.Contains((cell + 1) % 17);
        });
        AssertEqual(0, errors.Count);
        AssertEqual(0, locks.Count);
    }

    private static void Run(string name, Action test)
    {
        try
        {
            test();
            Console.WriteLine($"PASS: {name}");
        }
        catch (Exception error)
        {
            failures++;
            Console.Error.WriteLine($"FAIL: {name}\n  {error.Message}");
        }
    }

    private static void AssertTrue(bool value)
    {
        if (!value)
            throw new InvalidOperationException("Expected true, got false.");
    }

    private static void AssertFalse(bool value)
    {
        if (value)
            throw new InvalidOperationException("Expected false, got true.");
    }

    private static void AssertEqual<T>(T expected, T actual) where T : notnull
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new InvalidOperationException($"Expected {expected}, got {actual}.");
    }
}
