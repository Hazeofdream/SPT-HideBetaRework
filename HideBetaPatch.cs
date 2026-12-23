using HarmonyLib;
using System.Reflection;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace HideBetaRework.Patches
{
    internal static class MenuScreenCleaner
    {
        internal static void Clean(MenuScreen menuScreen)
        {
            if (menuScreen == null)
            {
                return;
            }

            // Was _alphaWarningGameObject before 5.0.
            var warning = menuScreen._warningGameObject;
            if (warning != null)
            {
                warning.SetActive(false);
            }

            // Was _toggleGameModeButton before 5.0.
            var gameModeButton = menuScreen._changeGameModeButton;
            if (gameModeButton != null)
            {
                gameModeButton.gameObject.SetActive(false);
            }
        }
    }

    internal class HideBetaReworkPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuScreen), nameof(MenuScreen.ChangeToReconnectionAvailable));
        }

        [PatchPostfix]
        static void Postfix(MenuScreen __instance)
        {
            MenuScreenCleaner.Clean(__instance);
        }
    }
}
