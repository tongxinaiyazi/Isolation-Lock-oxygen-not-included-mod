using HarmonyLib;
using IsolationLockMod.Core;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace IsolationLockMod
{
    internal static class WorkPatchHelpers
    {
        internal static bool IsDuplicant(ChoreConsumer consumer)
        {
            return consumer != null && consumer.GetComponent<MinionIdentity>() != null;
        }
    }

    [HarmonyPatch(typeof(ChoreConsumer), nameof(ChoreConsumer.CanReach), typeof(IApproachable))]
    internal static class ChoreConsumerCanReachPatch
    {
        private static bool Prefix(ChoreConsumer __instance, IApproachable approachable, ref bool __result)
        {
            if (!WorkPatchHelpers.IsDuplicant(__instance) || !IsolationLockRegistry.TargetIntersectsLockedCell(approachable))
                return true;

            __result = false;
            return false;
        }
    }

    [HarmonyPatch]
    internal static class ChoreConsumerGetNavigationCostPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(ChoreConsumer),
                nameof(ChoreConsumer.GetNavigationCost),
                new[] { typeof(IApproachable), typeof(int).MakeByRefType() });
        }

        private static bool Prefix(ChoreConsumer __instance, IApproachable approachable, ref int cost, ref bool __result)
        {
            if (!WorkPatchHelpers.IsDuplicant(__instance) || !IsolationLockRegistry.TargetIntersectsLockedCell(approachable))
                return true;

            cost = int.MaxValue;
            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(ChoreConsumer), nameof(ChoreConsumer.IsWithinReach), typeof(IApproachable))]
    internal static class ChoreConsumerIsWithinReachPatch
    {
        private static bool Prefix(ChoreConsumer __instance, IApproachable approachable, ref bool __result)
        {
            if (!WorkPatchHelpers.IsDuplicant(__instance) || !IsolationLockRegistry.TargetIntersectsLockedCell(approachable))
                return true;

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(Pickupable), nameof(Pickupable.CouldBePickedUpByMinion), typeof(int))]
    internal static class PickupableCouldBePickedUpByMinionIdPatch
    {
        private static bool Prefix(Pickupable __instance, int carrierID, ref bool __result)
        {
            if (!IsolationLockRegistry.IsDuplicant(carrierID) || !IsolationLockRegistry.IsLocked(__instance.GetCell()))
                return true;

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(typeof(Pickupable), nameof(Pickupable.CouldBePickedUpByMinion), typeof(GameObject))]
    internal static class PickupableCouldBePickedUpByMinionObjectPatch
    {
        private static bool Prefix(Pickupable __instance, GameObject carrier, ref bool __result)
        {
            if (carrier == null || carrier.GetComponent<MinionIdentity>() == null || !IsolationLockRegistry.IsLocked(__instance.GetCell()))
                return true;

            __result = false;
            return false;
        }
    }

    [HarmonyPatch(
        typeof(FetchManager),
        nameof(FetchManager.IsFetchablePickup_Exclude),
        typeof(KPrefabID),
        typeof(Storage),
        typeof(float),
        typeof(HashSet<Tag>),
        typeof(Tag[]),
        typeof(Storage))]
    internal static class FetchManagerIsFetchablePickupExcludePatch
    {
        private static void Postfix(
            KPrefabID pickup_id,
            Storage destination,
            ref bool __result)
        {
            if (!__result || pickup_id == null || destination == null ||
                destination.GetComponent<MinionIdentity>() == null)
                return;

            Pickupable pickupable = pickup_id.GetComponent<Pickupable>();
            if (pickupable != null &&
                !IsolationRules.CanUseTarget(true, pickupable.GetCell(), IsolationLockRegistry.IsLocked))
                __result = false;
        }
    }
}
