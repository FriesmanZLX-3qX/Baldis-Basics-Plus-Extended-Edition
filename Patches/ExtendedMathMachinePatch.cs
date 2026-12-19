using HarmonyLib;
using BaldisBasicsPlusExtendedEdition.Game.Activities;
namespace BaldisBasicsPlusExtendedEdition.Patches;

[HarmonyPatch(typeof(MathMachine), "NewProblem")]
internal static class ExtendedMathMachinePatch
{
    [HarmonyPrefix]
    private static bool Prefix(MathMachine __instance)
    {
        if (__instance is ExtendedMathMachine extendedMathMachine)
        {
            extendedMathMachine.GenerateProblem();
            return false;
        }
        return true;
    }
}
