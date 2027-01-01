using BaldisBasicsPlusExtendedEdition.Cache;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Patches;

[HarmonyPatch(typeof(GameButton))]
public static class AnonymousButtonPatch //why not?
{
    private static void AttemptReplace(ref GameButtonBase buttonPre)
    {
        if (buttonPre is null) return;
        float chance = UnityEngine.Random.value;
        if (chance <= 0.40f)
        {
            if (buttonPre.GetType() == typeof(GameButton))
                buttonPre = ObjectCache.Objects["AnonymousButton"].GetComponent<GameButtonBase>();
            else if (buttonPre.GetType() == typeof(GameLever))
                buttonPre = ObjectCache.Objects["AnonymousButtonAsLever"].GetComponent<GameButtonBase>();
            else if (buttonPre.GetType() == typeof(GameValve))
                buttonPre = ObjectCache.Objects["AnonymousButtonAsValve"].GetComponent<GameButtonBase>();
        }
    }

    [HarmonyPatch(typeof(GameButton), nameof(GameButton.Build))]
    public static class AnonymousButtonBuildPatch
    {
        [HarmonyPrefix]
        private static void Prefix(ref GameButtonBase __0)
        {
            ;
            AttemptReplace(ref __0);

        }
    }

    [HarmonyPatch]
    public static class AnonymousButtonBuildInAreaPatch
    {
        private static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(GameButton), nameof(GameButton.BuildInArea),
                [typeof(EnvironmentController), typeof(IntVector2), typeof(int), typeof(GameObject), typeof(GameButtonBase), typeof(System.Random), typeof(bool).MakeByRefType()]);
        }

        [HarmonyPrefix]
        private static void Prefix(ref GameButtonBase __4)
        {
            AttemptReplace(ref __4);
        }
    }
}
