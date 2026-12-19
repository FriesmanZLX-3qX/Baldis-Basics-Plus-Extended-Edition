using UnityEngine;
using System.Collections.Generic;
using System;
using BaldisBasicsPlusExtendedEdition.Game.Objects.Effects;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Projectiles;

internal class DieProjectile : BaseProjectile
{
    private List<Type> effects;
    public override void InitializePrefab(int variant)
    {
        base.InitializePrefab(variant);
    }

    protected override void VirtualAwake()
    {
        base.VirtualAwake();
        usesGravity = true;
    }

    public override void OnLanded()
    {
        this.Roll();
    }

    private void Roll()
    {
        effects = [with(BaseEffect.allEffects)];
        if (effects.Count > 0)
        {
            BaseEffect effect = gameObject.AddComponent(effects[UnityEngine.Random.Range(0, effects.Count)]) as BaseEffect;
            effect.Activate();
        }
        else return;
    }
}
