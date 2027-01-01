using HarmonyLib;
using System.EnterpriseServices;
using System.Runtime.CompilerServices;

namespace BaldisBasicsPlusExtendedEdition.Patches;

[HarmonyPatch(typeof(GameButtonBase), "Pressed")]
public static class AnonymousValveReversePatch
{
    [HarmonyReversePatch]
    [MethodImpl(MethodImplOptions.NoInlining)]
    public static void Pressed(GameButtonBase button, int playerNumber)
    {
        //empty for a reason: this is a reverse patch ok?
    }
}