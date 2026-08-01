using System;
using System.Collections.Generic;
using System.Threading;

namespace IsolationLockMod.Core;

public sealed class LockCellSet
{
    private readonly Dictionary<int, int> referenceCounts = new();
    private readonly object sync = new();
    private int[] snapshot = Array.Empty<int>();

    public int Count => Volatile.Read(ref snapshot).Length;

    public bool Contains(int cell)
    {
        int[] current = Volatile.Read(ref snapshot);
        return Array.BinarySearch(current, cell) >= 0;
    }

    public void Register(int cell)
    {
        lock (sync)
        {
            if (referenceCounts.TryGetValue(cell, out int count))
            {
                referenceCounts[cell] = count + 1;
                return;
            }

            referenceCounts.Add(cell, 1);
            PublishSnapshot();
        }
    }

    public void Unregister(int cell)
    {
        lock (sync)
        {
            if (!referenceCounts.TryGetValue(cell, out int count))
                return;

            if (count > 1)
            {
                referenceCounts[cell] = count - 1;
                return;
            }

            referenceCounts.Remove(cell);
            PublishSnapshot();
        }
    }

    public int[] CopySnapshot()
    {
        int[] current = Volatile.Read(ref snapshot);
        return (int[])current.Clone();
    }

    public void Clear()
    {
        lock (sync)
        {
            referenceCounts.Clear();
            Volatile.Write(ref snapshot, Array.Empty<int>());
        }
    }

    private void PublishSnapshot()
    {
        int[] next = new int[referenceCounts.Count];
        referenceCounts.Keys.CopyTo(next, 0);
        Array.Sort(next);
        Volatile.Write(ref snapshot, next);
    }
}

