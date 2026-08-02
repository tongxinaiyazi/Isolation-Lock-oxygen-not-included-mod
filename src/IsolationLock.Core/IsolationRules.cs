using System;
using System.Collections.Generic;

namespace IsolationLockMod.Core;

public static class IsolationRules
{
    public static bool CanTraverse(
        bool isDuplicant,
        int fromCell,
        int toCell,
        Func<int, bool> isLocked)
    {
        if (isLocked is null)
            throw new ArgumentNullException(nameof(isLocked));

        return !isDuplicant || !isLocked(toCell) || isLocked(fromCell);
    }

    public static bool CanUseTarget(
        bool isDuplicant,
        int targetCell,
        Func<int, bool> isLocked)
    {
        if (isLocked is null)
            throw new ArgumentNullException(nameof(isLocked));

        return !isDuplicant || !isLocked(targetCell);
    }

    public static bool IntersectsLockedCells(
        IEnumerable<int> cells,
        Func<int, bool> isLocked)
    {
        if (cells is null)
            throw new ArgumentNullException(nameof(cells));
        if (isLocked is null)
            throw new ArgumentNullException(nameof(isLocked));

        foreach (int cell in cells)
        {
            if (isLocked(cell))
                return true;
        }

        return false;
    }
}
