using UnityEngine;
using HarmonyLib;

namespace DiscoElysium32x9.Patches;

[HarmonyPatch(typeof(GlobalUIFitter))]
internal static class GlobalUIFitterPatches
{
    [HarmonyPostfix]
    [HarmonyPatch(nameof(GlobalUIFitter.RefreshAspect))]
    private static void RefreshAspectPostfix()
    {
        if (!Plugin.Is32x9())
        {
            return;
        }

        var fitter = GlobalUIFitter.Singleton;
        if (fitter == null)
        {
            return;
        }

        var rect = fitter.transform as RectTransform;
        if (rect == null)
        {
            return;
        }

        var size = rect.sizeDelta;
        var aspect = (float)Screen.width / Screen.height;
        var height = size.y > 0f ? size.y : 1080f;
        var targetWidth = height * aspect;

        if (targetWidth <= size.x)
        {
            return;
        }

        size.x = targetWidth;
        rect.sizeDelta = size;
        Plugin.Logger.LogInfo($"[Disco32x9] UI widened to {size.x}x{size.y}");
    }

    [HarmonyPrefix]
    [HarmonyPatch(nameof(GlobalUIFitter.OnOverscanChanged))]
    private static bool OnOverscanChangedPrefix()
    {
        return !Plugin.Is32x9();
    }
}
