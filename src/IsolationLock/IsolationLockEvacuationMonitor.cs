using UnityEngine;

namespace IsolationLockMod
{
    public sealed class IsolationLockEvacuationMonitor : KMonoBehaviour, ISim1000ms
    {
        private const int MaxSearchRadius = 64;
        private const float SuccessfulRetrySeconds = 2f;
        private const float BlockedRetrySeconds = 5f;
        private static readonly CellOffset[] DestinationOffset = { new CellOffset(0, 0) };
        private KPrefabID prefabId;
        private Navigator navigator;
        private float retrySeconds;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            prefabId = GetComponent<KPrefabID>();
            navigator = GetComponent<Navigator>();
            if (prefabId != null)
                IsolationLockRegistry.RegisterDuplicant(prefabId.InstanceID);
        }

        protected override void OnCleanUp()
        {
            if (prefabId != null)
                IsolationLockRegistry.UnregisterDuplicant(prefabId.InstanceID);
            base.OnCleanUp();
        }

        public void Sim1000ms(float dt)
        {
            if (navigator == null)
                return;

            int origin = Grid.PosToCell(this);
            if (!IsolationLockRegistry.IsLocked(origin))
            {
                retrySeconds = 0f;
                return;
            }

            ChoreDriver driver = GetComponent<ChoreDriver>();
            if (driver != null && driver.GetCurrentChore() != null)
                driver.StopChore();

            if (retrySeconds > 0f)
            {
                retrySeconds -= dt;
                return;
            }

            int destination = FindNearestReachableUnlockedCell(origin);
            if (Grid.IsValidCell(destination))
            {
                navigator.GoTo(destination, DestinationOffset);
                retrySeconds = SuccessfulRetrySeconds;
            }
            else
            {
                retrySeconds = BlockedRetrySeconds;
            }
        }

        private int FindNearestReachableUnlockedCell(int origin)
        {
            int originX = Grid.CellColumn(origin);
            int originY = Grid.CellRow(origin);
            int maxRadius = System.Math.Min(
                MaxSearchRadius,
                System.Math.Max(Grid.WidthInCells, Grid.HeightInCells));

            for (int radius = 1; radius <= maxRadius; radius++)
            {
                for (int dx = -radius; dx <= radius; dx++)
                {
                    int top = TryCandidate(originX + dx, originY + radius);
                    if (Grid.IsValidCell(top))
                        return top;

                    int bottom = TryCandidate(originX + dx, originY - radius);
                    if (Grid.IsValidCell(bottom))
                        return bottom;
                }

                for (int dy = -radius + 1; dy < radius; dy++)
                {
                    int right = TryCandidate(originX + radius, originY + dy);
                    if (Grid.IsValidCell(right))
                        return right;

                    int left = TryCandidate(originX - radius, originY + dy);
                    if (Grid.IsValidCell(left))
                        return left;
                }
            }

            return Grid.InvalidCell;
        }

        private int TryCandidate(int x, int y)
        {
            if (x < 0 || y < 0 || x >= Grid.WidthInCells || y >= Grid.HeightInCells)
                return Grid.InvalidCell;

            int cell = Grid.XYToCell(x, y);
            if (IsolationLockRegistry.IsLocked(cell))
                return Grid.InvalidCell;

            return navigator.CanReach(cell, DestinationOffset) ? cell : Grid.InvalidCell;
        }
    }
}
