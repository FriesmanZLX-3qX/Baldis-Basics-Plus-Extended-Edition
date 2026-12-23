using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Game;
using BaldisBasicsPlusExtendedEdition.Helpers;
using HarmonyLib;
using MTM101BaldAPI;
using MTM101BaldAPI.Registers;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Patches;
    [HarmonyPatch(typeof(BaseGameManager), nameof(BaseGameManager.EndGame))]
    public static class BaseGameManagerEndGamePatch//thank you chatgpt, i hate you as always
    {
        [HarmonyPrefix]
        public static bool Prefix(Transform player, Baldi baldi)
        {
            return !CoreGameManagerEndGamePatch.TryStartViewerMail(baldi);
        }
    }

    [HarmonyPatch(typeof(CoreGameManager), nameof(CoreGameManager.EndGame))]
    public static class CoreGameManagerEndGamePatch//thank you chatgpt, i hate you as always
    {
        [HarmonyPrefix]
        public static bool Prefix(Transform player, Baldi baldi)
        {
            return !TryStartViewerMail(baldi);
        }
    public static bool TryStartViewerMail(Baldi baldi)
    {
        var controller = ObjectCache.Objects["viewerMailObject"].GetComponent<ViewerMailController>();
        return controller.TryActivate(Singleton<CoreGameManager>.Instance.GetPlayer(0), baldi);
    }
}

