using System.Reflection;
using Il2Cpp;
using UnityEngine;

namespace ModSettingsSearch
{
    internal static class ModSettingsAccess
    {
        // ModSettingsGUI is internal, so it's reached by reflection. Resolved in the static constructor because
        // MelonLoader applies the Harmony patches (which need the type) before OnInitializeMelon runs.
        internal static readonly System.Type GuiType = typeof(ModSettings.ModSettingsBase).Assembly.GetType("ModSettings.ModSettingsGUI");
        private static readonly FieldInfo selectedIndex = GuiType?.GetField("selectedIndex", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly MethodInfo getGui = GuiType != null ? typeof(Component).GetMethod("GetComponent", System.Type.EmptyTypes)?.MakeGenericMethod(GuiType) : null;

        private static readonly FieldInfo pagesByMod = typeof(ModSettings.ModSettingsBase).Assembly.GetType("ModSettings.ModSettingsMenu")?.GetField("settingsByModName", BindingFlags.Static | BindingFlags.NonPublic);
        private static readonly FieldInfo currentTab = GuiType?.GetField("currentTab", BindingFlags.Instance | BindingFlags.NonPublic);
        private static readonly FieldInfo scrollSlider = GuiType?.GetField("scrollBarSlider", BindingFlags.Instance | BindingFlags.NonPublic);

        // the tab ModSettings clones from the Quality tab; the mod picker is the old Quality combo box
        internal static GameObject GetTab(Panel_OptionsMenu panel) => panel.transform.Find("Pages/ModSettings")?.gameObject;

        internal static ConsoleComboBox GetSelector(GameObject tab) => tab?.transform.Find("GameObject/Quality")?.GetComponent<ConsoleComboBox>();

        // row ModSettings has highlighted for keyboard/controller navigation, 0 is the mod picker
        internal static int GetSelectedRow(GameObject tab)
        {
            if (selectedIndex == null || getGui == null)
                return -1;
            try
            {
                object gui = getGui.Invoke(tab.transform, null);
                return gui != null ? (int)selectedIndex.GetValue(gui) : -1;
            }
            catch (System.Exception ex)
            {
                ModSettingsSearchMod.WarnOnce("selectedIndex", "Could not read the ModSettings selected row: " + ex.Message);
                return -1;
            }
        }

        private static readonly System.Type keybindingType = typeof(ModSettings.ModSettingsBase).Assembly.GetType("ModSettings.CustomKeybinding");

        private static readonly FieldInfo searchingForKey = keybindingType?.GetField("searchingForKey", BindingFlags.Instance | BindingFlags.NonPublic);

        // true while one of ModSettings' keybind rows is waiting for the player to press a key
        internal static bool IsWaitingForKeybind(GameObject tab)
        {
            if (tab == null || keybindingType == null || searchingForKey == null)
                return false;
            try
            {
                foreach (Component c in tab.GetComponentsInChildren(Il2CppInterop.Runtime.Il2CppType.From(keybindingType), false))
                {
                    if (c != null && searchingForKey.GetValue(c) is true)
                        return true;
                }
            }
            catch (System.Exception ex)
            {
                ModSettingsSearchMod.WarnOnce("keybind", "Could not check ModSettings keybind rows: " + ex.Message);
            }
            return false;
        }

        // ModSettings already limits the picker's items to mods with a visible page and sorts them with
        // List<string>.Sort() on the Il2Cpp side (culture compare, so "[Tiny Tweaks]" comes first).
        // Copy that order as-is rather than sorting again.
        internal static List<string> GetModNames(ConsoleComboBox selector)
        {
            var names = new List<string>();
            foreach (string name in selector.items)
                if (!string.IsNullOrEmpty(name))
                    names.Add(name);
            return names;
        }

        // Same path as the arrow buttons: the value setter doesn't fire onChange, and ModSettings wired
        // onChange to SelectMod(modSelector.value).
        internal static void SelectMod(ConsoleComboBox selector, string mod)
        {
            if (selector.value == mod)
                return;
            selector.value = mod;
            EventDelegate.Execute(selector.onChange);
        }

        // every settings page ModSettings registered, by mod name (null if ModSettings changes)
        internal static SortedDictionary<string, List<ModSettings.ModSettingsBase>> GetPages() =>
            pagesByMod?.GetValue(null) as SortedDictionary<string, List<ModSettings.ModSettingsBase>>;

        // Highlights a row on the open mod page and scrolls it into view, the way arrow-key navigation would.
        // item is the row's index in the page's menu items (0 is the mod picker). The page lays out a frame
        // or two after it's selected, so this is safe to repeat until it sticks.
        internal static void ShowSetting(GameObject tab, int item)
        {
            if (selectedIndex == null || getGui == null || currentTab == null || scrollSlider == null)
                return;
            object gui = getGui.Invoke(tab.transform, null);
            object page = currentTab.GetValue(gui);
            var items = (Il2CppSystem.Collections.Generic.List<GameObject>)page.GetType().GetField("menuItems", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(page);
            if (item >= items.Count)
                return;

            selectedIndex.SetValue(gui, item);

            // same maths as ModSettings' own scroll-into-view, but leaving a row of context above
            float y = -items[item].transform.localPosition.y;
            float range = (float)page.GetType().GetField("scrollBarHeight", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(page);
            if (y > 0f && range > 0f)
                ((UISlider)scrollSlider.GetValue(gui)).value = Mathf.Clamp01((y - 66f) / range);
        }
    }
}
