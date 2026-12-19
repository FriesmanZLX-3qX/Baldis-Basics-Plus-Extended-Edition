using BaldisBasicsPlusExtendedEdition.Cache;
using MTM101BaldAPI;
using MTM101BaldAPI.Reflection;
using UnityEngine;
using System.Collections.Generic;
using MTM101BaldAPI.PlusExtensions;
using System.Collections;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects
{
    public class StarOrb : MonoBehaviour, IPrefab
    {
        private enum Move
        {
            Dash,
            Hover
        }
        private Move state;
        private Vector3 dashDir;
        private float timer;
        private float speed;
        private float dashDur;
        private float hoverDur;
        private GameObject child;
        private PropagatedAudioManager audMan;
        private PropagatedAudioManager _tempEntityAudMan;
        private void Awake()
        {
            audMan = gameObject.AddComponent<PropagatedAudioManager>();
            audMan.ReflectionSetVariable("soundOnStart", new SoundObject[] { AssetCache.soundObjs["ext_heavenly_loopable"] });
            audMan.ReflectionSetVariable("loopOnStart", (object)true);
            audMan.ReflectionSetVariable("maxDistance", (object)40f);
            audMan.ReflectionSetVariable("minDistance", (object)10f);
        }

        private void Start()
        {
            speed = Random.Range(0f, 19f);
            dashDur = Random.Range(0f, 1f);
            hoverDur = Random.Range(0f, 0.9f);
            this.Begin();
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            switch (state)
            {
                case Move.Dash:
                    transform.position += dashDir * speed * Time.deltaTime;
                    if (timer <= 0f)
                    {
                        state = Move.Hover;
                        timer = hoverDur;
                    }
                    break;
                case Move.Hover:
                    if (timer <= 0f)
                    {
                        Begin();
                    }
                    break;
            }
        }

        public void InitializePrefab(int variant)
        {
            child = new()
            {
                name = "StarOrbRenderer"
            };
            child.transform.SetParent(this.transform, false);
            child.layer = LayerMask.NameToLayer("Billboard");
            SpriteRenderer renderer = child.AddComponent<SpriteRenderer>();
            renderer.material = ObjectCreators.SpriteMaterial;
            renderer.sprite = AssetCache.sprites["starOrb"];
            BoxCollider box = gameObject.AddComponent<BoxCollider>();
            box.size = new(3f, 3f, 3f);
            box.isTrigger = true;
            Rigidbody _unnecessaryAtTheLeast = box.gameObject.AddComponent<Rigidbody>();
            _unnecessaryAtTheLeast.isKinematic = true;
            _unnecessaryAtTheLeast.useGravity = false;
        }

        private void Begin()
        {
            dashDir = RandomDirectionOk();
            state = Move.Dash;
            timer = dashDur;
        }

        private Vector3 RandomDirectionOk()
        {
            Vector3 dir = Random.insideUnitSphere.normalized;
            return new(dir.x, dir.y, dir.z);
        }

        private void OnTriggerEnter(Collider other)
        {
            global::Entity entity = other.GetComponentInParent<Entity>();
            if (entity is null) return;
            MatchActivityBalloon _balloonToNotTeleport = other.GetComponentInParent<MatchActivityBalloon>();
            float _chance = Random.value;
            if (_chance <= 0.50f)
            {
                if (_balloonToNotTeleport is null) ///so that there are not going to be problems with the balloon dude.
                    this.TeleportEntity(e: entity);
            }
        }

        private void TeleportEntity(Entity e)
        {
            lock (this) ///anyway is this even necessary hahaha
            {
                List<Cell> cells = Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.rooms[Random.Range(0, Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.rooms.Count)].AllEntitySafeCellsNoGarbage();
                Cell _IChoose = cells[Random.Range(0, cells.Count)];
                e.Teleport(_IChoose.RandomCenterWorldPosition);
                
                _tempEntityAudMan = e.gameObject.GetComponent<PropagatedAudioManager>();
                if (_tempEntityAudMan is null) return;
                _tempEntityAudMan.PlaySingle(AssetCache.soundObjs["teleport"]);
            }
        }
    }
}
