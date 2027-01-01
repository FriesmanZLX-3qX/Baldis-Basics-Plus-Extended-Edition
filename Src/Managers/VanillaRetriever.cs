using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Helpers;
using MTM101BaldAPI.AssetTools;
using System;
using System.Reflection;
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
        AssetCache.mats.Add("zestyMachine", AssetHelper.LoadAsset<Material>("ZestyMachine"));
        ObjectCache.Objects.Add("button", Array.Find(Array.FindAll(Resources.FindObjectsOfTypeAll<GameObject>(), x => x.name == "GameButton"), x => x.gameObject.activeSelf && x.transform.parent == null));
        AssetCache.mats.Add("nobillboard", AssetHelper.LoadAsset<Material>("SpriteStandard_NoBillboard"));
        ObjectCache.Objects.Add("lever", Array.Find(Array.FindAll(Resources.FindObjectsOfTypeAll<GameObject>(),  x => x.name == "GameLever"), x => x.gameObject.activeSelf && x.transform.parent == null && !x.gameObject.scene.IsValid()));
        ObjectCache.Objects.Add("valve", Array.Find(Array.FindAll(Resources.FindObjectsOfTypeAll<GameObject>(), x => x.name == "GameValve"), x => x.gameObject.activeSelf && x.transform.parent == null));
        AssetCache.sprites.Add("elixir_small", AssetHelper.LoadAsset<Sprite>("InvisibilityElixirIcon_Small"));
        ObjectCache.weightedBuilder = AssetHelper.LoadAsset<Structure_EnvironmentObjectPlacer>("Structure_EnvironmentObjectBuilder_Weighted");
    }
}