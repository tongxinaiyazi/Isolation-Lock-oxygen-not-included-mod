using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using IsolationLockMod.Core;
using UnityEngine;

namespace IsolationLockMod
{
    public static class IsolationLockRegistry
    {
        private static readonly LockCellSet LockedCells = new LockCellSet();
        private static readonly ConcurrentDictionary<int, byte> DuplicantIds = new ConcurrentDictionary<int, byte>();

        public static int Count => LockedCells.Count;

        public static void Register(int cell)
        {
            if (!Grid.IsValidCell(cell))
                return;

            LockedCells.Register(cell);
            RefreshDuplicants();
        }

        public static void Unregister(int cell)
        {
            if (!Grid.IsValidCell(cell))
                return;

            LockedCells.Unregister(cell);
            RefreshDuplicants();
        }

        public static bool IsLocked(int cell)
        {
            return LockedCells.Contains(cell);
        }

        public static int[] CopyLockedCells()
        {
            return LockedCells.CopySnapshot();
        }

        public static void RegisterDuplicant(int prefabInstanceId)
        {
            if (prefabInstanceId != KPrefabID.InvalidInstanceID)
                DuplicantIds[prefabInstanceId] = 0;
        }

        public static void UnregisterDuplicant(int prefabInstanceId)
        {
            DuplicantIds.TryRemove(prefabInstanceId, out _);
        }

        public static bool IsDuplicant(int prefabInstanceId)
        {
            return DuplicantIds.ContainsKey(prefabInstanceId);
        }

        public static bool TargetIntersectsLockedCell(GameObject target)
        {
            if (target == null)
                return false;

            Building building = target.GetComponent<Building>();
            if (building != null && IsolationRules.IntersectsLockedCells(building.PlacementCells, IsLocked))
                return true;

            return IsLocked(Grid.PosToCell(target));
        }

        public static bool TargetIntersectsLockedCell(IApproachable target)
        {
            if (target == null)
                return false;

            Component component = target as Component;
            if (component != null && TargetIntersectsLockedCell(component.gameObject))
                return true;

            return IsLocked(target.GetCell());
        }

        public static bool ChoreIntersectsLockedCell(Chore chore)
        {
            if (chore == null)
                return false;

            if (chore is EatChore)
            {
                RationMonitor.Instance rationMonitor = chore.gameObject.GetSMI<RationMonitor.Instance>();
                Edible edible = rationMonitor == null ? null : rationMonitor.GetEdible();
                if (edible != null && TargetIntersectsLockedCell(edible.gameObject))
                    return true;
            }

            if (chore is BingeEatChore bingeEatChore && bingeEatChore.smi != null)
            {
                Edible edible = bingeEatChore.smi.sm.ediblesource.Get<Edible>(bingeEatChore.smi);
                if (edible != null && TargetIntersectsLockedCell(edible.gameObject))
                    return true;
            }

            FetchChore fetch = chore as FetchChore;
            if (fetch != null && fetch.fetchTarget != null && TargetIntersectsLockedCell(fetch.fetchTarget.gameObject))
                return true;

            return TargetIntersectsLockedCell(chore.gameObject);
        }

        public static void Reset()
        {
            LockedCells.Clear();
            DuplicantIds.Clear();
        }

        private static void RefreshDuplicants()
        {
            if (Components.LiveMinionIdentities == null)
                return;

            var identities = new List<MinionIdentity>(Components.LiveMinionIdentities.Items);
            foreach (MinionIdentity identity in identities)
            {
                if (identity == null)
                    continue;

                Navigator navigator = identity.GetComponent<Navigator>();
                if (navigator != null)
                    navigator.UpdateProbe(true);

                ChoreDriver driver = identity.GetComponent<ChoreDriver>();
                if (driver == null)
                    continue;

                Chore chore = driver.GetCurrentChore();
                if (IsLocked(Grid.PosToCell(identity)) || ChoreIntersectsLockedCell(chore))
                    driver.StopChore();
            }
        }
    }
}
