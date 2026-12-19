using System.Collections;
using UnityEngine;
namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Effects
{
    public class FlipEffect : BaseEffect
    {
        private float timer;
        private float time = 10;
        private PlayerManager player;
        public override void Activate()
        {
            base.Activate();
            timer = time;
            player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            player.plm.Entity.Flip();
            StartCoroutine(FlipFlipisadipdip());
        }

        private IEnumerator FlipFlipisadipdip()
        {
            while (timer > 0f)
            {
                timer -= Time.deltaTime * player.ec.EnvironmentTimeScale;
                yield return null;
            }
            player.plm.Entity.Flip();
            Destroy(this.gameObject);
        }
    }
}
