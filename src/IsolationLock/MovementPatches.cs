using HarmonyLib;
using IsolationLockMod.Core;
using UnityEngine;

namespace IsolationLockMod
{
    [HarmonyPatch(typeof(BaseMinionConfig), nameof(BaseMinionConfig.BaseMinion))]
    internal static class BaseMinionConfigBaseMinionPatch
    {
        private static void Postfix(GameObject __result)
        {
            __result.AddOrGet<IsolationLockEvacuationMonitor>();
        }
    }

    [HarmonyPatch(typeof(MinionPathFinderAbilities), nameof(MinionPathFinderAbilities.TraversePath))]
    internal static class MinionPathFinderAbilitiesTraversePathPatch
    {
        private static bool Prefix(
            int from_cell,
            int transition_id,
            Navigator ___navigator,
            int ___prefabInstanceID,
            ref bool __result)
        {
            if (!IsolationLockRegistry.IsDuplicant(___prefabInstanceID) || object.ReferenceEquals(___navigator, null))
                return true;

            NavGrid grid = ___navigator.NavGrid;
            NavGrid.Transition[] transitions = grid == null ? null : grid.transitions;
            if (transitions == null || transition_id < 0 || transition_id >= transitions.Length)
                return true;

            NavGrid.Transition transition = transitions[transition_id];
            int destination = Grid.OffsetCell(from_cell, transition.x, transition.y);
            if (IsolationRules.CanTraverse(true, from_cell, destination, IsolationLockRegistry.IsLocked))
                return true;

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(Navigator), nameof(Navigator.BeginTransition))]
    internal static class NavigatorBeginTransitionPatch
    {
        private static bool Prefix(Navigator __instance, NavGrid.Transition transition)
        {
            if (__instance.GetComponent<MinionIdentity>() == null)
                return true;

            int origin = __instance.GetAnchorCell();
            int destination = Grid.OffsetCell(origin, transition.x, transition.y);
            if (IsolationRules.CanTraverse(true, origin, destination, IsolationLockRegistry.IsLocked))
                return true;

            __instance.Stop(false, true);
            __instance.UpdateProbe(true);
            return false;
        }
    }
}
