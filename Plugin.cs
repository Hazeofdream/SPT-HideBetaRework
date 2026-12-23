using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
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

            new HideVersionPatch().Enable();
            new HideVersionRefreshPatch().Enable();
            //new HideTopGlowPatch().Enable();
            new HideGameModePatch().Enable();
            new HideGameModeButtonShowPatch().Enable();
        }
    }
}
