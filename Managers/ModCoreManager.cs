using BaldisBasicsPlusExtendedEdition.Compatibility;
using BepInEx.Bootstrap;
using MTM101BaldAPI.Registers;

namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class ModCoreManager
{
    public static void StartInitialize()
    {
        AssetsManager.Initialize();
        LoadingEvents.RegisterOnAssetsLoaded(ExtendedPlugin.Instance.Info, GameManager.Initialize, LoadingEventOrder.Pre);
        LoadingEvents.RegisterOnAssetsLoaded(ExtendedPlugin.Instance.Info, OnStudioLoaded, LoadingEventOrder.Post);
        LoadingEvents.RegisterOnAssetsLoaded(ExtendedPlugin.Instance.Info, VanillaRetriever.Initialize, LoadingEventOrder.Start);
    }

    private static void OnStudioLoaded()
    {
        if (Chainloader.PluginInfos.ContainsKey("mtm101.rulerp.baldiplus.levelstudio"))
        {
            LevelStudioCompatibility.Initialize();
        }
    }
}
