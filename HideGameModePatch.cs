using HarmonyLib;
using System.Linq;
using System.Reflection;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace HideBetaRework.Patches
{
    // MenuScreen.Show turns the game mode button back on via ChangeGameModeButton.Show(EGameMode).
    // That call is inlined into MenuScreen.Show by IL2CPP, so a patch on ChangeGameModeButton.Show
    // never runs; patch the caller and clean up after it instead.
    internal class HideGameModePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            // Show(matchmaker, expansionsInfo, modeDescriptor, profile, seasonalRewardController),
            // not the Show(MainMenuBaseScreenController) override.
            return AccessTools.GetDeclaredMethods(typeof(MenuScreen))
                .FirstOrDefault(m => m.Name == nameof(MenuScreen.Show) && m.GetParameters().Length == 5);
        }

        [PatchPostfix]
        static void Postfix(MenuScreen __instance)
        {
            MenuScreenCleaner.Clean(__instance);
        }
    }
}
