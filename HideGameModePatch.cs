using HarmonyLib;
using System.Reflection;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace HideBetaRework.Patches
{
    // The PvE/PvP toggle is now MenuScreen._changeGameModeButton (EFT.UI.ChangeGameModeButton).
    internal class HideGameModePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(MenuScreen), nameof(MenuScreen.ChangeToReconnectionAvailable));
        }

        [PatchPostfix]
        static void Postfix(MenuScreen __instance)
        {
            var button = __instance._changeGameModeButton;
            if (button != null)
            {
                button.gameObject.SetActive(false);
            }
        }
    }

    // ChangeGameModeButton.Show(EGameMode) can turn the button back on, so hide it after that too.
    internal class HideGameModeButtonShowPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(ChangeGameModeButton), nameof(ChangeGameModeButton.Show));
        }

        [PatchPostfix]
        static void Postfix(ChangeGameModeButton __instance)
        {
            __instance.gameObject.SetActive(false);
        }
    }
}
