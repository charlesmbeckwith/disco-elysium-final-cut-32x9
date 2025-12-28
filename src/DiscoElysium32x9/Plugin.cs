using System.Collections;
using System;
using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using BepInEx.Unity.IL2CPP.Utils.Collections;
using HarmonyLib;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DiscoElysium32x9;

[BepInPlugin("com.michaely03.discoelysium32x9", "DiscoElysium32x9", "2.0.0")]
public sealed class Plugin : BasePlugin
{
    internal static ManualLogSource Logger = null!;
    private static CoroutineHost? _host;

    public override void Load()
    {
        Logger = Log;
        Logger.LogInfo("DiscoElysium32x9 plugin loaded.");

        var harmony = new Harmony("com.michaely03.discoelysium32x9");
        harmony.PatchAll();

        ClassInjector.RegisterTypeInIl2Cpp<CoroutineHost>();
        var hostObject = new GameObject("DiscoElysium32x9.Host");
        UnityEngine.Object.DontDestroyOnLoad(hostObject);
        _host = hostObject.AddComponent<CoroutineHost>();

        var handler = DelegateSupport.ConvertDelegate<UnityEngine.Events.UnityAction<Scene, LoadSceneMode>>(OnSceneLoaded);
        SceneManager.add_sceneLoaded(handler);
    }

    internal static bool Is32x9()
    {
        var ratio = (float)Screen.width / Screen.height;
        return ratio >= 3.2f;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (!Is32x9())
        {
            return;
        }

        foreach (var cam in Camera.allCameras)
        {
            cam.rect = new Rect(0f, 0f, 1f, 1f);
        }

        _host?.StartCoroutine(ApplyHudFixesNextFrame().WrapToIl2Cpp());
        Logger.LogInfo("[Disco32x9] normalized scene '" + scene.name + "'");
    }

    private IEnumerator ApplyHudFixesNextFrame()
    {
        yield return null;
        ApplyHudFixes();
    }

    private static void ApplyHudFixes()
    {
        // TODO: Populate HUD fix logic once we extract the iterator body.
    }

    internal static GameObject? FindByPath(string path)
    {
        if (string.IsNullOrEmpty(path))
        {
            return null;
        }

        var parts = path.Split('/');
        if (parts.Length == 0)
        {
            return null;
        }

        Transform? current = null;
        foreach (var t in Resources.FindObjectsOfTypeAll<Transform>())
        {
            if (t.parent != null)
            {
                continue;
            }

            if (string.Equals(t.name, parts[0], StringComparison.OrdinalIgnoreCase))
            {
                current = t;
                break;
            }
        }

        if (current == null)
        {
            return null;
        }

        for (var i = 1; i < parts.Length; i++)
        {
            var found = false;
            for (var c = 0; c < current.childCount; c++)
            {
                var child = current.GetChild(c);
                if (!string.Equals(child.name, parts[i], StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                current = child;
                found = true;
                break;
            }

            if (!found)
            {
                return null;
            }
        }

        return current.gameObject;
    }
}

internal sealed class CoroutineHost : MonoBehaviour
{
}
