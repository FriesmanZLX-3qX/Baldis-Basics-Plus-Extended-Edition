using BaldisBasicsPlusExtendedEdition.Cache;
using MTM101BaldAPI;
using MTM101BaldAPI.Reflection;
using UnityEngine;
using System.Collections.Generic;
using MTM101BaldAPI.PlusExtensions;
using System.Collections;
using BaldisBasicsPlusExtendedEdition.Patches;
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
            GameObject _again = new("Buffer");
            _again.transform.SetParent(this.transform, false);
            BoxCollider _buff = _again.AddComponent<BoxCollider>();
            _buff.size = new(1.5f, 1.5f, 1.5f);
            _buff.gameObject.layer = LayerMask.NameToLayer("Default");
            _buff.isTrigger = false;
            _buff.name = "Default";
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
            List<RoomController> rooms = Singleton<CoreGameManager>.Instance.GetPlayer(0).ec.rooms;
            List<Cell> cells = [];
            foreach (RoomController room in rooms)
            {
                IEnumerable<Cell> crazy = (IEnumerable<Cell>)room.AllEntitySafeCellsNoGarbage();
                if (crazy is not null)
                {
                    cells.AddRange(crazy);
                }
                else
                {
                    foreach (Cell cell in room.cells)
                    {
                        if (cell == null || cell.room == null || cell.Null) continue;
                        cells.Add(cell);
                    }
                }
            }
            if (cells.Count <= 0)
            {
                return;
            }
            Cell _IChoose = cells[Random.Range(0, cells.Count)];
            e.Teleport(_IChoose.RandomCenterWorldPosition);
            _tempEntityAudMan = e.gameObject.GetComponentInChildren<PropagatedAudioManager>() ?? e.gameObject.GetComponent<PropagatedAudioManager>();
            if (_tempEntityAudMan is null) return;
            else _tempEntityAudMan.PlaySingle(AssetCache.soundObjs["teleport"]);
        }
    }
}