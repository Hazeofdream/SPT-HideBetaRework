using HarmonyLib;
using System.Collections;
using System.Reflection;
using EFT.UI;
using UnityEngine;
using SPT.Reflection.Patching;

namespace HideBetaRework.Patches
{
    internal static class VersionLabelHider
    {
        private static readonly FieldInfo LabelsField = AccessTools.Field(typeof(LocalizedText), "_labels");

        internal static void Hide(PreloaderUI preloaderUI)
        {
            LocalizedText versionLabel = preloaderUI?._alphaVersionLabel;
            if (versionLabel == null)
            {
                return;
            }

            if (LabelsField?.GetValue(versionLabel) is IEnumerable labels)
            {
                foreach (object label in labels)
                {
                    if (label is Behaviour behaviour && behaviour != null)
                    {
                        behaviour.enabled = false;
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
