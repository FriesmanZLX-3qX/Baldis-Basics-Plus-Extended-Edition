using UnityEngine;
using System.Collections.Generic;
using BaldisBasicsPlusExtendedEdition.Cache;
namespace BaldisBasicsPlusExtendedEdition.Game.Structures;

public class Structure_StarOrbSpawner : StructureBuilder
{
    private void Awake()
    {
    }

    public override void OnGenerationFinished(LevelBuilder lb)
    {
        base.OnGenerationFinished(lb);
        this.SpawnOrbs(UnityEngine.Random.Range(parameters.minMax[0].x, parameters.minMax[0].z + 1));
    }

    private void SpawnOrbs(int minMax)
    {
        List<RoomController> rooms = ec.rooms;
        List<Cell> candidates = [];
        candidates.AddRange(ec.mainHall.GetTilesOfShape(TileShapeMask.Open | TileShapeMask.Closed | TileShapeMask.Corner | TileShapeMask.Straight, CellCoverage.None, true));
        foreach (RoomController room in rooms)
        {
            for (int j = 0; j < room.cells.Count; j++)
            {
                Cell cell = room.cells[j];
                if (cell == null || cell.Null) continue;
                candidates.Add(cell);
            }
        }
        if (candidates.Count == 0) return;
        for (int k = 0; k < minMax; k++)
        {
            Cell cell = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            GameObject.Instantiate(ObjectCache.Objects["starOrbPre"], cell.RandomCenterWorldPosition, Quaternion.identity); ///yes this is how you spawn orbs my friend
        }
    }
}
