using System;
using System.IO;
using MelonLoader;
using MelonLoader.Utils;

namespace ModSettingsSearch
{
    // moves the mod from the old Mods/ModSettingsSearch/ subfolder to the loose layout
    // (Mods/ModSettingsSearch.dll + Mods/ModSettingsSearch.json).
    // MelonLoader locks a loaded dll on Windows, so the old dll may only be renamed on the first launch
    // and gets deleted on the next one, along with the empty folder.
    internal static class OldFolderCleanup
    {
        private const string RemovedSuffix = ".rem";

        internal static void Run()
        {
            try
            {
                string mods = MelonEnvironment.ModsDirectory;
                string oldDir = Path.Combine(mods, "ModSettingsSearch");
                if (!Directory.Exists(oldDir))
                    return;

                string looseDll = Path.Combine(mods, "ModSettingsSearch.dll");
                string looseJson = Path.Combine(mods, "ModSettingsSearch.json");
                string oldDll = Path.Combine(oldDir, "ModSettingsSearch.dll");
                string oldJson = Path.Combine(oldDir, "ModSettingsSearch.json");
                string oldManifest = Path.Combine(oldDir, "manifest.json");

                // keep the player's settings
                if (File.Exists(oldJson))
                {
                    if (!File.Exists(looseJson))
                    {
                        File.Move(oldJson, looseJson);
                        MelonLogger.Msg("Moved settings from Mods/ModSettingsSearch/ModSettingsSearch.json to Mods/ModSettingsSearch.json.");
                    }
                    else
                    {
                        File.Delete(oldJson);
                    }
                }

                // if the new dll was copied into the old folder instead of Mods, put a copy loose so the mod keeps loading
                if (!File.Exists(looseDll) && File.Exists(oldDll))
                {
                    File.Copy(oldDll, looseDll);
                    MelonLogger.Msg("Copied ModSettingsSearch.dll from Mods/ModSettingsSearch/ to Mods/.");
                }

                // without manifest.json MelonLoader won't load the old folder on the next launch
                if (File.Exists(oldManifest))
                    File.Delete(oldManifest);

                // leftovers renamed on an earlier launch
                foreach (string rem in Directory.GetFiles(oldDir, "*" + RemovedSuffix))
                    TryDelete(rem);

                if (File.Exists(oldDll) && File.Exists(looseDll))
                    RemoveOldDll(oldDll);

                if (Directory.Exists(oldDir) && Directory.GetFileSystemEntries(oldDir).Length == 0)
                {
                    Directory.Delete(oldDir);
                    MelonLogger.Msg("Removed the old Mods/ModSettingsSearch/ folder.");
                }
                else if (Directory.Exists(oldDir))
                {
                    MelonLogger.Msg("Mods/ModSettingsSearch/ still has files left; it will be cleaned up on the next launch. You can also delete it by hand.");
                }
            }
            catch (Exception e)
            {
                MelonLogger.Warning("Couldn't clean up the old Mods/ModSettingsSearch/ folder: " + e.Message);
            }
        }

        private static void RemoveOldDll(string oldDll)
        {
            if (TryDelete(oldDll))
            {
                MelonLogger.Msg("Removed the old Mods/ModSettingsSearch/ModSettingsSearch.dll.");
                return;
            }

            // loaded and locked: rename it so it isn't a dll any more, and delete it next launch
            try
            {
                string rem = oldDll + RemovedSuffix;
                if (File.Exists(rem))
                    File.Delete(rem);
                File.Move(oldDll, rem);
                MelonLogger.Msg("Renamed the old Mods/ModSettingsSearch/ModSettingsSearch.dll; it will be removed on the next launch.");
            }
            catch (Exception)
            {
                MelonLogger.Warning("The old Mods/ModSettingsSearch/ModSettingsSearch.dll is in use and will be removed on a later launch. You can also close the game and delete Mods/ModSettingsSearch/ yourself.");
            }
        }

        private static bool TryDelete(string path)
        {
            try
            {
                File.Delete(path);
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }
    }
}
