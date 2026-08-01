using UnityEngine;

namespace IsolationLockMod
{
    public sealed class IsolationLockComponent : KMonoBehaviour
    {
        private int registeredCell = Grid.InvalidCell;

        protected override void OnSpawn()
        {
            base.OnSpawn();
            registeredCell = Grid.PosToCell(this);
            IsolationLockRegistry.Register(registeredCell);
        }

        protected override void OnCleanUp()
        {
            IsolationLockRegistry.Unregister(registeredCell);
            registeredCell = Grid.InvalidCell;
            base.OnCleanUp();
        }
    }
}
