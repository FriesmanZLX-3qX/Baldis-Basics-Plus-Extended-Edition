using BaldisBasicsPlusExtendedEdition.Helpers;
using BaldisBasicsPlusExtendedEdition.Cache;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Managers;

internal static class VanillaRetriever ///i don't know why i used it less often
{
    public static void Initialize()
    {
        AssetCache.soundObjs.Add("clock_wind", AssetHelper.LoadAsset<SoundObject>("ClockWind"));
        AssetCache.soundObjs.Add("teleport", AssetHelper.LoadAsset<SoundObject>("Teleport"));
        AssetCache.soundObjs.Add("thud", AssetHelper.LoadAsset<SoundObject>("LockDoorStop"));
        AssetCache.textures.Add("carpet", AssetHelper.LoadAsset<Texture2D>("Carpet"));
        AssetCache.textures.Add("normalCeiling", AssetHelper.LoadAsset<Texture2D>("CeilingNoLight"));
    }
}
