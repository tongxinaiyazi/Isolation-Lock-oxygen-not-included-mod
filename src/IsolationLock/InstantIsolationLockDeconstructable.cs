using UnityEngine;

namespace IsolationLockMod
{
    public sealed class InstantIsolationLockDeconstructable : Workable
    {
        private static readonly EventSystem.IntraObjectHandler<InstantIsolationLockDeconstructable> RefreshDelegate =
            new EventSystem.IntraObjectHandler<InstantIsolationLockDeconstructable>((component, data) => component.RefreshUserMenu());

        private static readonly EventSystem.IntraObjectHandler<InstantIsolationLockDeconstructable> DeconstructDelegate =
            new EventSystem.IntraObjectHandler<InstantIsolationLockDeconstructable>((component, data) => component.Remove());

        protected override void OnPrefabInit()
        {
            base.OnPrefabInit();
            Subscribe((int)GameHashes.RefreshUserMenu, RefreshDelegate);
            Subscribe((int)GameHashes.MarkForDeconstruct, DeconstructDelegate);

            Building building = GetComponent<Building>();
            if (building != null)
            {
                CellOffset[][] table = OffsetGroups.InvertedStandardTable;
                CellOffset[][] offsets = OffsetGroups.BuildReachabilityTable(building.Def.PlacementOffsets, table, null);
                SetOffsetTable(offsets);
            }
        }

        public void Remove()
        {
            gameObject.DeleteObject();
        }

        private void RefreshUserMenu()
        {
            if (Game.Instance == null)
                return;

            var button = new KIconButtonMenu.ButtonInfo(
                "action_deconstruct",
                STRINGS.UI.USERMENUACTIONS.REMOVEISOLATIONLOCK.NAME,
                Remove,
                global::Action.NumActions,
                null,
                null,
                null,
                STRINGS.UI.USERMENUACTIONS.REMOVEISOLATIONLOCK.TOOLTIP);
            Game.Instance.userMenu.AddButton(gameObject, button, 0f);
        }
    }
}
