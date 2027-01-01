using BaldisBasicsPlusExtendedEdition.Cache;
using HarmonyLib;
using MTM101BaldAPI;
using System.Reflection;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Buttons;

public class AnonymousButton : GameButton, IPrefab
{
    private static readonly FieldInfo pressedMat = AccessTools.Field(typeof(GameButton), "pressedMaterial");
    private static readonly FieldInfo unpressedMat = AccessTools.Field(typeof(GameButton), "unPressedMaterial");
    private static readonly FieldInfo pressedOffMat = AccessTools.Field(typeof(GameButton), "pressedOffMaterial");
    private static readonly FieldInfo unpressedOffMat = AccessTools.Field(typeof(GameButton), "unPressedOffMaterial");
    private static readonly FieldInfo audPress = AccessTools.Field(typeof(GameButton), "audPress"); //gonna leave just audPress there cuz why audUnpress
    private static readonly FieldInfo meshRenderer = AccessTools.Field(typeof(GameButton), "meshRenderer");
    private static readonly FieldInfo audMan = AccessTools.Field(typeof(GameButton), "audMan");
    private readonly Material mat = AssetCache.mats["nobillboard"];
    private readonly Texture2D tex = AssetCache.textures["anonymous_button"];

    public void InitializePrefab(int variant)
    {
        Material oker = new(mat);
        oker.SetMainTexture(tex);
        pressedMat.SetValue(this, oker);
        unpressedMat.SetValue(this, oker);
        Material darker = new(oker);
        darker.SetColor(new(0.2f, 0.2f, 0.2f, 1f));
        darker.SetMainTexture(tex);
        pressedOffMat.SetValue(this, darker);
        unpressedOffMat.SetValue(this, darker);
        audPress.SetValue(this, AssetCache.soundObjs["ext_anonymousbutton_press"]);
        MeshRenderer _mesh = (MeshRenderer)meshRenderer.GetValue(this);
        _mesh.sharedMaterial = powered ? oker : darker;
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = false;
        source.spatialBlend = 1f;
    }

    protected override void Pressed(int playerNumber)
    {
        float num = Random.value; //random!!!1!!11
        if (num <= 0.5f)
        {
            base.Pressed(playerNumber);
        }
        else
        {
            AudioManager manager = (AudioManager)audMan.GetValue(this);
            SoundObject sound = (SoundObject)audPress.GetValue(this);

            manager.PlaySingle(sound);
        }
    }
}
