using BaldisBasicsPlusExtendedEdition.Cache;
using System.Collections;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Objects;

public class QMarkSpring : TileBasedObject, IPrefab
{
    private GameObject child;
    private Sprite sprite = AssetCache.sprites["qmark_spring"];
    private float timer;
    private readonly float time = 20;
    private Sprite gauge = AssetCache.sprites["elixir_small"];
    private BoxCollider box;
    private SpriteRenderer renderer;
    private float disabledColorVal = 0.5f;
    private float activeColorVal = 1f;
    private float colorVal = 1f;
    private float transition = 0.6f;
    public void InitializePrefab(int variant)
    {
        child = new("name", typeof(SpriteRenderer));
        renderer = child.GetComponent<SpriteRenderer>();
        Material mat = new(AssetCache.mats["nobillboard"]);
        renderer.material = mat;
        renderer.sprite = sprite;
        box = gameObject.AddComponent<BoxCollider>();
        box.size = new(2f, 2f, 2f);
        box.center = Vector3.zero;
        box.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        Entity e = other.GetComponentInParent<Entity>();
        PlayerManager player = other.GetComponentInParent<PlayerManager>();
        if (e)
        {
            e.SetHidden(true);
            e.StartCoroutine(Entity(e));
        }
        else if (player)
        {
            player.SetHidden(true);
            player.StartCoroutine(Player(player, time));
        }
        this.StartCoroutine(Cooldown());
    }

    private IEnumerator Entity(Entity entity)
    {
        this.timer = this.time;
        while (timer > 0)
        {
            this.timer -= Time.deltaTime * entity.Ec.EnvironmentTimeScale;
            yield return (object)null;
        }
        entity.SetHidden(false);
        yield break;
    }

    private IEnumerator Player(PlayerManager pm, float time)
    {
        float @base = time;
        HudGauge hud = Singleton<CoreGameManager>.Instance.GetHud(0).gaugeManager.ActivateNewGauge(gauge, time);
        while (time > 0)
        {
            time -= Time.deltaTime * pm.plm.Entity.Ec.EnvironmentTimeScale;
            hud.SetValue(@base, time);
            yield return (object)null;
        }
        pm.SetHidden(false);
        hud?.Deactivate();
        yield break;
    }

    private IEnumerator Cooldown()
    {
        if (box.enabled == true)
        {
            box.enabled = false;
        }
        while (colorVal > disabledColorVal)
        {
            colorVal = Mathf.Max(colorVal - Time.deltaTime * transition, disabledColorVal);
            Color color = new(colorVal, colorVal, colorVal, 1f);
            renderer.color = color;
            yield return null;
        }
        float timer = 20f;
        while (timer > 0)
        {
            timer -= Time.deltaTime * ec.EnvironmentTimeScale;
            yield return null;
        }
        while (colorVal < activeColorVal)
        {
            colorVal = Mathf.Min(colorVal + Time.deltaTime * transition, activeColorVal);
            Color color = new(colorVal, colorVal, colorVal, 1f);
            renderer.color = color;
            yield return null;
        }
        box.enabled = true;
    }
}
