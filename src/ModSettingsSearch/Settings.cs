using System.IO;
using System.Reflection;
using MelonLoader;
using ModSettings;

namespace ModSettingsSearch
{
    internal sealed class ModSettingsSearchSettings : JsonModSettings
    {
        public ModSettingsSearchSettings()
            : base(Path.Combine("ModSettingsSearch", "ModSettingsSearch.json"))
        {
        }

        [Name("CTRL+F Opens Search Box")]
        [Description("CTRL+F takes you to OPTIONS > MOD SETTINGS and opens the search popup. Turn this off if you only want CTRL+F to open MOD SETTINGS, without the popup.")]
        public bool ctrlFOpensSearch = true;

        [Name("Auto-Focus Search Box")]
        [Description("When the search popup opens, the search box is focused so you can type right away. Turn this off if you want the list active first.")]
        public bool autoFocus = false;
    }

    internal static class Settings
    {
        internal static ModSettingsSearchSettings Page;

        // default true if the page hasn't loaded yet, matching the in-game default
        internal static bool CtrlFOpensSearch => Page == null || Page.ctrlFOpensSearch;
        internal static bool AutoFocus => Page != null && Page.autoFocus;

        internal static void OnLoad()
        {
            RemoveLegacyPrefs();
            Page = new ModSettingsSearchSettings();
            Page.AddToModSettings("Mod Settings Search");
        }

        // earlier local builds stored these in MelonPreferences. RemoveCategoryFromFile skips the
        // default cfg, so drop the [ModSettingsSearch] table on the loaded document and save it now
        // (so it stays gone even if the game is killed). Other sections are left alone.
        private static void RemoveLegacyPrefs()
        {
            try
            {
                var category = MelonPreferences.GetCategory("ModSettingsSearch");
                if (category != null)
                {
                    foreach (string id in new[] { "CtrlFHotkey", "AutoFocus", "AutoOpen" })
                        if (category.HasEntry(id))
                            category.DeleteEntry(id);
                }

                var defaultFile = typeof(MelonPreferences)
                    .GetField("DefaultFile", BindingFlags.Static | BindingFlags.NonPublic)
                    ?.GetValue(null);
                if (defaultFile == null)
                    return;

                var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
                var remove = defaultFile.GetType().GetMethod("RemoveCategoryFromDocument", flags);
                if (remove == null || !true.Equals(remove.Invoke(defaultFile, new object[] { "ModSettingsSearch" })))
                    return;

                defaultFile.GetType().GetMethod("Save", flags)?.Invoke(defaultFile, null);
            }
            catch (System.Exception ex)
            {
                MelonLogger.Warning("Couldn't remove the leftover [ModSettingsSearch] section from MelonPreferences.cfg: " + ex.Message);
            }
        }
    }
}
