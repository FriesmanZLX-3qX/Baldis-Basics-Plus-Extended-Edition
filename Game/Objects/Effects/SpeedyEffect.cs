using UnityEngine;
using System.Collections;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Effects
{
    public class SpeedyEffect : BaseEffect
    {
        private MovementModifier mod = new(Vector3.zero, 2f);
        private float timer = 0f;
        private float countdown = 15f;

        public override void InitializePrefab(int variant)
        {
            base.InitializePrefab(variant);
        }

        protected override void VirtualStart()
        {
            base.VirtualStart();
        }

        public override void Activate()
        {
            base.Activate();
            timer = countdown;
            Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.Entity.ExternalActivity.moveMods.Add(mod);
            StartCoroutine(Decrease());
        }

        private IEnumerator Decrease()
        {
            while (timer > 0f)
            {
                timer -= Time.deltaTime;
                yield return null;
            }
            Singleton<CoreGameManager>.Instance.GetPlayer(0).plm.Entity.ExternalActivity.moveMods.Remove(mod);
            PostActivation();
        }

        protected override void PostActivation()
        {
            base.PostActivation();
            Destroy(this.gameObject);
        }
    }
}
