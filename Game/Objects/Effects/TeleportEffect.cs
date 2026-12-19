using System.Collections.Generic;
using UnityEngine;

namespace BaldisBasicsPlusExtendedEdition.Game.Objects.Effects
{
    public class TeleportEffect : BaseEffect
    {
        public override void Activate()
        {
            PlayerManager player = Singleton<CoreGameManager>.Instance.GetPlayer(0);
            EnvironmentController ec = player.ec;
            List<Cell> validCells = player.ec.AllTilesNoGarbage(false, false);
            validCells.RemoveAll(x => !x.IsEntitySafeCell);
            if (validCells.Count == 0) return;
            Cell oneToSend = validCells[Random.Range(0, validCells.Count)];
            player.plm.Entity.Teleport(oneToSend.CenterWorldPosition);
            Destroy(this.gameObject);
        }
    }
}
