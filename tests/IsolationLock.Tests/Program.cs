using System.Collections.Concurrent;
using IsolationLockMod.Core;

namespace IsolationLockMod.Tests;

internal static class Program
{
    private static int failures;

    private static int Main()
    {
        Run("Duplicant cannot enter a locked cell", DuplicantCannotEnterLockedCell);
        Run("Duplicant can leave a locked cell", DuplicantCanLeaveLockedCell);
        Run("Non-duplicant can enter a locked cell", NonDuplicantCanEnterLockedCell);
        Run("Unlocked traversal remains allowed", UnlockedTraversalRemainsAllowed);
        Run("Footprint intersection detects any locked cell", FootprintIntersectionDetectsAnyLockedCell);
        Run("Duplicate registration is reference counted", DuplicateRegistrationIsReferenceCounted);
        Run("Concurrent readers see valid snapshots", ConcurrentReadersSeeValidSnapshots);

        Console.WriteLine(failures == 0
            ? "All 7 IsolationLock core tests passed."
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

