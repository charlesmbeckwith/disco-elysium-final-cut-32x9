using HarmonyLib;
using UnityEngine;

namespace DiscoElysium32x9.Patches;

[HarmonyPatch(typeof(AspectUtility))]
internal static class AspectUtilityPatches
{
    [HarmonyPrefix]
    [HarmonyPatch(nameof(AspectUtility.SetAllCameras))]
    private static void SetAllCamerasPrefix()
    {
        if (!Plugin.Is32x9())
        {
            return;
        }

        AspectUtility.wantedAspectRatio = (float)Screen.width / Screen.height;
    }

    [HarmonyPostfix]
    [HarmonyPatch(nameof(AspectUtility.SetAllCameras))]
    private static void SetAllCamerasPostfix()
    {
        if (!Plugin.Is32x9())
        {
            return;
        }

        foreach (var cam in Camera.allCameras)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
        }

        var backgroundField = AccessTools.Field(typeof(AspectUtility), "backgroundCam");
        if (backgroundField == null)
        {
            return;
        }

        var backgroundCam = backgroundField.GetValue(null) as Camera;
        if (backgroundCam == null)
        {
            return;
        }

        backgroundCam.gameObject.SetActive(false);
    }
}
