using HarmonyLib;
using System.Reflection;
using EFT.UI;
using SPTushonka.Reflection.Patching;

namespace HideBetaRework.Patches
{
    internal static class VersionLabelHider
    {
        internal static void Hide(PreloaderUI preloaderUI)
        {
            LocalizedText versionLabel = preloaderUI?._alphaVersionLabel;
            if (versionLabel == null)
            {
                return;
            }

            // The text is drawn by these TMP components, which aren't necessarily
            // children of the LocalizedText's own GameObject. _labels is an
            // Il2Cpp List, so index it rather than enumerating it as IEnumerable.
            var labels = versionLabel._labels;
            if (labels != null)
            {
                for (int i = 0; i < labels.Count; i++)
                {
                    var label = labels[i];
                    if (label != null)
                    {
                        label.enabled = false;
                    }
                }
            }

            versionLabel.gameObject.SetActive(false);
        }
    }

    internal class HideVersionPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.Awake));
        }

        [PatchPostfix]
        static void Postfix(PreloaderUI __instance)
        {
            VersionLabelHider.Hide(__instance);
        }
    }

    internal class HideVersionRefreshPatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.RefreshCornerLabel));
        }

        [PatchPostfix]
        static void Postfix(PreloaderUI __instance)
        {
            VersionLabelHider.Hide(__instance);
        }
    }
}
