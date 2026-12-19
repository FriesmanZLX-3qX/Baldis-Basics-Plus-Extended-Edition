using BaldisBasicsPlusExtendedEdition.Cache;
using BaldisBasicsPlusExtendedEdition.Game.Objects.Projectiles;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Items
{
    internal class DieItem : Item, IPrefab
    {
        public void InitializePrefab(int variant)
        {
        }

        public override bool Use(PlayerManager player)
        {
            Transform transform = CoreGameManager.Instance.GetCamera(player.playerNumber).transform;
            Vector3 forward = transform.forward;
            Vector3 pos = player.transform.position + Vector3.up * 1.2f + forward * 1f;
            DieProjectile projectile = Object.Instantiate(ObjectCache.Entities["DieProjectile"]).gameObject.GetComponent<DieProjectile>();
            projectile.InitializePrefab(1);
            projectile.Initialize(player.ec, pos, player);
            projectile.transform.forward = forward;
            projectile.Launch(transform.forward);
            Destroy(gameObject);
            return true;
        }
    }
}
