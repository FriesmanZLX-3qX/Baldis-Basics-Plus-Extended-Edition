using BaldisBasicsPlusExtendedEdition.Helpers;
using BaldisBasicsPlusExtendedEdition.Cache;
namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class VanillaRetriever
{
    public static void Initialize()
    {
        AssetCache.soundObjs.Add("clock_wind", AssetHelper.LoadAsset<SoundObject>("ClockWind"));
        AssetCache.soundObjs.Add("teleport", AssetHelper.LoadAsset<SoundObject>("Teleport"));
        AssetCache.soundObjs.Add("thud", AssetHelper.LoadAsset<SoundObject>("LockDoorStop"));
    }
}
