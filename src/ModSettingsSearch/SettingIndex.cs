using System.Reflection;
using System.Text;
using Il2Cpp;
using ModSettings;

namespace ModSettingsSearch
{
    // one setting on a mod's page, with lowercase letters-and-digits copies of its text for matching
    internal sealed class SettingEntry
    {
        internal string Mod, Name;
        // row in the page's menu items, 0 is the mod picker
        internal int Item;
        internal string NameKey, DescKey, ContextKey;
    }

    internal static class SettingIndex
    {
        // "Fine rotation" and "FineRotation" or "ctrl+f" and "CTRL F" should all match each other
        internal static string Key(string text)
        {
            var sb = new StringBuilder();
            foreach (char c in text)
                if (char.IsLetterOrDigit(c))
                    sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        // Walks the pages ModSettings registered, in the same order it builds each mod's rows,
        // so Item lines up with that page's menu items.
        internal static List<SettingEntry> Build(List<string> mods)
        {
            var list = new List<SettingEntry>();
            var pages = ModSettingsAccess.GetPages();
            if (pages == null)
                return list;

            foreach (var (mod, modPages) in pages)
            {
                if (!mods.Contains(mod))
                    continue;

                int item = 1;
                string modKey = Key(mod);
                foreach (ModSettingsBase page in modPages)
                {
                    string section = string.Empty;
                    foreach (FieldInfo field in page.GetType().GetFields(BindingFlags.Instance | BindingFlags.Public))
                    {
                        var sectionAttr = field.GetCustomAttribute<SectionAttribute>();
                        if (sectionAttr != null)
                            section = Text(sectionAttr.Title, sectionAttr.Localize);

                        // hidden settings still take a row, they just aren't worth finding
                        if (page.IsFieldVisible(field.Name))
                        {
                            var name = field.GetCustomAttribute<NameAttribute>();
                            var desc = field.GetCustomAttribute<DescriptionAttribute>();
                            string nameText = Text(name.Name, name.Localize);
                            list.Add(new SettingEntry
                            {
                                Mod = mod,
                                Name = nameText,
                                Item = item,
                                NameKey = Key(nameText),
                                DescKey = desc == null ? string.Empty : Key(Text(desc.Description, desc.Localize)),
                                ContextKey = modKey + Key(section)
                            });
                        }
                        item++;
                    }
                }
            }
            return list;
        }

        private static string Text(string text, bool localize) => localize ? Localization.Get(text) : text;

        // Lower is better, -1 is no match. Every word has to turn up in the setting's name, description,
        // section or mod, and at least one in the name or description, so a mod's name alone doesn't
        // pull in all of its settings.
        internal static int Score(SettingEntry e, string[] words, bool useDescription)
        {
            int total = 0;
            bool own = false;
            foreach (string word in words)
            {
                int score;
                if (e.NameKey.StartsWith(word)) score = 0;
                else if (e.NameKey.Contains(word)) score = 1;
                else if (useDescription && e.DescKey.Contains(word)) score = 3;
                else if (e.ContextKey.Contains(word)) { total += 2; continue; }
                else return -1;
                own = true;
                total += score;
            }
            return own ? total : -1;
        }
    }
}
