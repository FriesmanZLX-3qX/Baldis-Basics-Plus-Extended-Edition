using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Patches;
using HarmonyLib;
using MTM101BaldAPI;
using System.Reflection;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Buttons;

public class AnonymousButtonAsValve : GameValve, IPrefab
{
    private readonly Material mat = AssetCache.mats["nobillboard"];
    private readonly Texture2D tex = AssetCache.textures["anonymous_button"];
    private Material newMat;
    private MeshRenderer renderer;
    private static readonly FieldInfo audOn = AccessTools.Field(typeof(GameValve), "audOn");
    private static readonly FieldInfo audOff = AccessTools.Field(typeof(GameValve), "audOff");
    private static readonly FieldInfo on = AccessTools.Field(typeof(GameValve), "on");
    private static readonly FieldInfo audMan = AccessTools.Field(typeof(GameValve), "audMan");
    private static readonly FieldInfo propagatedAudMan = AccessTools.Field(typeof(GameValve), "propagatedAudMan");
    public void InitializePrefab(int variant)
    {
        newMat = new(mat);
        newMat.SetMainTexture(tex);
        renderer = transform.Find("Wall").GetComponent<MeshRenderer>();
        Material[] materials = renderer.sharedMaterials;
        for (int i = 0; i < materials.Length; i++)
        {
            materials[i] = newMat;
        }
        renderer.sharedMaterials = materials;
        renderer.GetComponent<Animator>().enabled = false;
    }

    private string GetPath(Transform target)
    {
        string path = target.name;

        while (target.parent != null)
        {
            target = target.parent;
            path = target.name + "/" + path;
        }

        return path;
    }

    protected override void Pressed(int playerNumber)
    {
        if (Random.value <= 0.5f)
        {
            AnonymousValveReversePatch.Pressed(this, playerNumber);
            Set(!(bool)on.GetValue(this));
            foreach (IButtonReceiver receiver in buttonReceivers)
            {
                receiver.ButtonPressed(true);
            }
        }
        else
        {
            (AccessTools.Field(typeof(GameValve), "audMan").GetValue(this) as AudioManager).PlaySingle(audOn.GetValue(this) as SoundObject);
        }
    }

    private void LateUpdate()
    {
        if (renderer != null && renderer.sharedMaterial != newMat)
        {
            renderer.sharedMaterial = newMat;
        }
    }

    public override void Set(bool val)
    {
        on.SetValue(this, val);
        if ((bool)on.GetValue(this))
        {
            (audMan.GetValue(this) as AudioManager).PlaySingle(audOn.GetValue(this) as SoundObject);
            ((PropagatedAudioManager)propagatedAudMan.GetValue(this)).Pause(pause: false);
        }
        else
        {
            (audMan.GetValue(this) as AudioManager).PlaySingle(audOff.GetValue(this) as SoundObject);
            ((PropagatedAudioManager)propagatedAudMan.GetValue(this)).Pause(pause: true);
        }
    }
}
