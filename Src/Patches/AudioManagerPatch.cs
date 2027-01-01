using HarmonyLib;
using UnityEngine;

[HarmonyPatch(typeof(AudioManager), "VirtualAwake")]
public static class AudioManagerVirtualAwakePatch // i really hate you chatgtp
{
    private static void Prefix(AudioManager __instance)
    {
        // Vanilla requires audioDevice to be assigned.
        if (__instance.audioDevice != null)
            return;

        // First, look for an AudioSource on the manager itself.
        AudioSource source = __instance.GetComponent<AudioSource>();

        // If it isn't there, search its children (including inactive ones).
        if (source == null)
            source = __instance.GetComponentInChildren<AudioSource>(true);

        // Last-resort fallback.
        if (source == null)
        {
            source = __instance.gameObject.AddComponent<AudioSource>();
        }

        __instance.audioDevice = source;
    }
}