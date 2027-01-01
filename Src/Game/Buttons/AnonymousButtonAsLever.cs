using BaldisBasicsPlusExtendedEdition.Cache;
using HarmonyLib;
using MTM101BaldAPI;
using Steamworks;
using System.Reflection;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Buttons;

public class AnonymousButtonAsLever : GameLever, IPrefab
{
    private static readonly FieldInfo onMat = AccessTools.Field(typeof(GameLever), "onMat");
    private static readonly FieldInfo offMat = AccessTools.Field(typeof(GameLever), "offMat");
    private static readonly FieldInfo meshRenderer = AccessTools.Field(typeof(GameLever), "meshRenderer");
    private static readonly FieldInfo audOn = AccessTools.Field(typeof(GameLever), "audOn");
    private static readonly FieldInfo audOff = AccessTools.Field(typeof(GameLever), "audOff");
    private readonly Material mat = AssetCache.mats["nobillboard"];
    private readonly Texture2D tex = AssetCache.textures["anonymous_button"];
    private readonly SoundObject noise = AssetCache.soundObjs["ext_anonymousbutton_press"];
    private Material newMat;

    public void InitializePrefab(int variant)
    {
        newMat = new(mat);
        newMat.SetMainTexture(tex);
        onMat.SetValue(this, newMat);
        offMat.SetValue(this, newMat);
        ((MeshRenderer)meshRenderer.GetValue(this)).sharedMaterial = newMat;
        audOn.SetValue(this, noise);
        audOff.SetValue(this, noise);
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;
    }

    protected override void Pressed(int playerNumber)
    {
        if (Random.value <= 0.50)
        {
            base.Pressed(playerNumber);
        }
        else
        {
            ((AudioManager)AccessTools.Field(typeof(GameLever), "audMan").GetValue(this)).PlaySingle(noise);
        }
    }
}
