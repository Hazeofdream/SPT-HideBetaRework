using BepInEx;
using BepInEx.Logging;
using HideBetaRework.Patches;

namespace HideBetaRework
{
    [BepInPlugin("com.mainmenucleaner", "MainMenuCleaner", "1.3.0")]
    public class Plugin : BaseUnityPlugin
    {
        public static ManualLogSource LogSource;

        private void Awake()
        {
            LogSource = Logger;
            LogSource.LogInfo("MainMenuCleaner loaded!");

            new HideBetaReworkPatch().Enable();
            new HideVersionPatch().Enable();
            new HideVersionRefreshPatch().Enable();
            //new HideTopGlowPatch().Enable();
            new HideGameModePatch().Enable();
        }
    }
}