using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using HarmonyLib;
using UnityEngine;

namespace IsolationLockMod
{
    [HarmonyPatch(typeof(GeneratedBuildings), nameof(GeneratedBuildings.LoadGeneratedBuildings))]
    internal static class GeneratedBuildingsLoadGeneratedBuildingsPatch
    {
        private static void Prefix()
        {
            Localization.RegisterForTranslation(typeof(STRINGS));
            LocString.CreateLocStringKeys(typeof(STRINGS), null);
            LoadCurrentTranslation();

            ModUtil.AddBuildingToPlanScreen(
                "Base",
                IsolationLockConfig.Id,
                "ladders",
                "Ladder",
                ModUtil.BuildingOrdering.After);
        }

        private static void LoadCurrentTranslation()
        {
            Localization.Locale locale = Localization.GetLocale();
            if (locale == null || string.IsNullOrEmpty(locale.Code))
                return;

            string assemblyDirectory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrEmpty(assemblyDirectory))
                return;

            int archivedIndex = assemblyDirectory.IndexOf("archived_versions", StringComparison.OrdinalIgnoreCase);
            if (archivedIndex >= 0)
                assemblyDirectory = assemblyDirectory.Substring(0, archivedIndex).TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);

            string path = Path.Combine(assemblyDirectory, "translations", locale.Code + ".po");
            if (File.Exists(path))
                Localization.OverloadStrings(Localization.LoadStringsFile(path, false));
        }
    }

    [HarmonyPatch(typeof(BuildingDef), nameof(BuildingDef.MaterialsAvailable))]
    internal static class BuildingDefMaterialsAvailablePatch
    {
        private static bool Prefix(BuildingDef __instance, ref bool __result)
        {
            if (__instance.name != IsolationLockConfig.Id)
                return true;

            __result = true;
            return false;
        }
    }

    [HarmonyPatch(typeof(BuildingDef), nameof(BuildingDef.Instantiate))]
    internal static class BuildingDefInstantiatePatch
    {
        private static bool Prefix(
            Vector3 pos,
            Orientation orientation,
            IList<Tag> selected_elements,
            BuildingDef __instance,
            ref GameObject __result)
        {
            if (__instance.name != IsolationLockConfig.Id)
                return true;

            var elements = selected_elements == null
                ? new List<Tag>(1)
                : new List<Tag>(selected_elements);
            Tag vacuum = TagManager.Create("Vacuum");
            if (elements.Count == 0)
                elements.Add(vacuum);
            else
                elements[0] = vacuum;

            __result = __instance.Build(
                Grid.PosToCell(pos),
                orientation,
                null,
                elements,
                293.15f,
                false,
                GameClock.Instance.GetTime());
            return false;
        }
    }

    [HarmonyPatch(typeof(ProductInfoScreen), nameof(ProductInfoScreen.SetMaterials))]
    internal static class ProductInfoScreenSetMaterialsPatch
    {
        private static void Postfix(ProductInfoScreen __instance, BuildingDef def)
        {
            if (def != null && def.name == IsolationLockConfig.Id)
                __instance.materialSelectionPanel.gameObject.SetActive(false);
        }
    }

    [HarmonyPatch(typeof(Game), "OnCleanUp")]
    internal static class GameOnCleanUpPatch
    {
        private static void Postfix()
        {
            IsolationLockRegistry.Reset();
        }
    }

    [HarmonyPatch(typeof(FilteredDragTool), "GetDefaultFilters")]
    internal static class FilteredDragToolGetDefaultFiltersPatch
    {
        private static void Postfix(FilteredDragTool __instance, ref ToolParameterMenu.ToggleData[] filters)
        {
            if (!(__instance is DeconstructTool))
                return;

            int oldLength = filters == null ? 0 : filters.Length;
            Array.Resize(ref filters, oldLength + 1);
            filters[oldLength] = new ToolParameterMenu.ToggleData(
                IsolationLockConfig.FilterLayer,
                ToolParameterMenu.ToggleState.On,
                false);
        }
    }

    [HarmonyPatch(typeof(FilteredDragTool), nameof(FilteredDragTool.GetFilterLayerFromGameObject))]
    internal static class FilteredDragToolGetFilterLayerFromGameObjectPatch
    {
        private static void Postfix(GameObject input, ref string __result)
        {
            KPrefabID prefab = input == null ? null : input.GetComponent<KPrefabID>();
            if (prefab != null && prefab.PrefabTag == IsolationLockConfig.Id)
                __result = IsolationLockConfig.FilterLayer;
        }
    }

    [HarmonyPatch(typeof(FilteredDragTool), "GetObjectLayerFromFilterLayer")]
    internal static class FilteredDragToolGetObjectLayerFromFilterLayerPatch
    {
        private static bool Prefix(string filter_layer, ref ObjectLayer __result)
        {
            if (filter_layer != IsolationLockConfig.FilterLayer)
                return true;

            __result = ObjectLayer.FillPlacer;
            return false;
        }
    }
}
