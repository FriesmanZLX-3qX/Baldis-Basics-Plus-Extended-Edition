using System.Collections;
using System.Runtime.InteropServices.ComTypes;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Effects
{
    public class SquishEffect : BaseEffect
    {
        private float timer;
        private float time = 20f;
        private PlayerManager player;
        public override void InitializePrefab(int variant)
        {
            base.InitializePrefab(variant);
        }

        public override void Activate()
        {
            base.Activate();
            timer = time;
            player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            player.plm.Entity.Squish(time);
            StartCoroutine(IWillDestroyMeself());
        }

        private IEnumerator IWillDestroyMeself()
        {
            while (timer > 0f)
            {
                timer -= Time.deltaTime * player.ec.EnvironmentTimeScale;
                yield return null;
            }
            Destroy(this.gameObject);
        }
    }
}
