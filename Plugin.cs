using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using SPTushonka.Reflection.Patching;
using HideBetaRework.Patches;

namespace HideBetaRework
{
    [BepInPlugin("com.mainmenucleaner", "MainMenuCleaner", "2.0.0")]
    public class Plugin : BasePlugin
    {
        public static ManualLogSource LogSource;

        public override void Load()
        {
            LogSource = Log;
            LogSource.LogInfo("MainMenuCleaner loaded!");

            TryEnable(() => new HideBetaReworkPatch());
            TryEnable(() => new HideGameModePatch());
            TryEnable(() => new HideVersionPatch());
            TryEnable(() => new HideVersionRefreshPatch());
            //TryEnable(() => new HideTopGlowPatch());
        }

        // ModulePatch.Enable throws when a target is missing (e.g. renamed by a game update);
        // keep one broken patch from stopping the rest.
        private static void TryEnable(Func<ModulePatch> create)
        {
            try
            {
                create().Enable();
            }
            catch (Exception ex)
            {
                LogSource.LogError($"Failed to enable patch: {ex.Message}");
            }
        }
    }
}
