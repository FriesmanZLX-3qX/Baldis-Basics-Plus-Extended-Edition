using HarmonyLib;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Patches;

[HarmonyPatch(typeof(StructureBuilder), nameof(StructureBuilder.Initialize))]
internal static class StructureBuilderPatch
{
    [HarmonyPrefix]
    private static void Prefix(StructureBuilder __instance, EnvironmentController ec, StructureParameters parameters)
    {
        Debug.Log($"initializing {__instance.name}.");
    }

    [HarmonyPostfix]
    private static void Postfix(StructureBuilder __instance, EnvironmentController ec, StructureParameters parameters)
    {
        Debug.Log($"initialized {__instance.name}.");
    }
}
