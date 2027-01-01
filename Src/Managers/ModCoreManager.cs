using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Compatibility;
using BepInEx.Bootstrap;
using MTM101BaldAPI.Registers;

namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class ModCoreManager
{
    public static void StartInitialize()
    {
        AssetsManager.Initialize();
        ModCoreManager.CustomMainMenuCompat();
        LoadingEvents.RegisterOnAssetsLoaded(ExtendedPlugin.Instance.Info, GameManager.Initialize, LoadingEventOrder.Pre);
        LoadingEvents.RegisterOnAssetsLoaded(ExtendedPlugin.Instance.Info, OnStudioLoaded, LoadingEventOrder.Post);
    }

    private static void OnStudioLoaded()
    {
        if (Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudio"))
        {
            LevelStudioCompatibility.Initialize();
        }
    }

    private static void CustomMainMenuCompat()
    {
        if (Chainloader.PluginInfos.ContainsKey("pixelguy.pixelmodding.baldiplus.custommainmenusapi"))
        {
            CustomMainMenusAPI.MainMenuObject.CreateMenuObject("ExtendedEdition_MainMenu", AssetCache.sprites["titleScreen"]);
        }
    }
}
