using System;
using System.IO;
using System.Reflection;

namespace IsolationLockMod
{
    internal static class IsolationLockLocalization
    {
        private const string PrefabRoot =
            "STRINGS.BUILDINGS.PREFABS.ISOLATIONLOCKBUILDING.";

        internal static void Register()
        {
            Localization.RegisterForTranslation(typeof(IsolationLockConfig));
            LoadCurrentTranslation();
            LocString.CreateLocStringKeys(typeof(IsolationLockConfig), null);

            global::Strings.Add(
                PrefabRoot + "NAME",
                global::STRINGS.UI.FormatAsLink(
                    IsolationLockConfig.DisplayName,
                    IsolationLockConfig.Id));
            global::Strings.Add(
                PrefabRoot + "DESC",
                IsolationLockConfig.Description);
            global::Strings.Add(
                PrefabRoot + "EFFECT",
                IsolationLockConfig.Effect);
            global::Strings.Add(
                "STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.NAME",
                IsolationLockConfig.FilterName);
            global::Strings.Add(
                "STRINGS.UI.TOOLS.FILTERLAYERS.ISOLATIONLOCK.TOOLTIP",
                IsolationLockConfig.FilterTooltip);
        }

        private static void LoadCurrentTranslation()
        {
            Localization.Locale locale = Localization.GetLocale();
            if (locale == null || string.IsNullOrEmpty(locale.Code))
                return;

            string assemblyDirectory =
                Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
            if (string.IsNullOrEmpty(assemblyDirectory))
                return;

            int archivedIndex = assemblyDirectory.IndexOf(
                "archived_versions",
                StringComparison.OrdinalIgnoreCase);
            if (archivedIndex >= 0)
            {
                assemblyDirectory = assemblyDirectory
                    .Substring(0, archivedIndex)
                    .TrimEnd(
                        Path.DirectorySeparatorChar,
                        Path.AltDirectorySeparatorChar);
            }

            string path = Path.Combine(
                assemblyDirectory,
                "translations",
                locale.Code + ".po");
            if (File.Exists(path))
            {
                Localization.OverloadStrings(
                    Localization.LoadStringsFile(path, false));
            }
        }
    }
}
