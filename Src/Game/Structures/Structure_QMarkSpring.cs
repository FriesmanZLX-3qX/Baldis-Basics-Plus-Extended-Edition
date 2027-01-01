using UnityEngine;
using System.Collections.Generic;
using BaldisBasicsPlusExtendedEdition.Cache;
namespace BaldisBasicsPlusExtendedEdition.Game.Structures;

public class Structure_QMarkSpring : StructureBuilder
{
    List<Cell> candidates;
    public override void PostOpenCalcGenerate(LevelGenerator lg, System.Random rng)
    {
        base.PostOpenCalcGenerate(lg, rng);
        candidates.AddRange(ec.mainHall.GetTilesOfShape(TileShapeMask.Open | TileShapeMask.Straight | TileShapeMask.Corner | TileShapeMask.End, CellCoverage.Center | CellCoverage.Down, true));
        foreach (RoomController room in ec.rooms)
        {
            candidates.AddRange(room.GetTilesOfShape(TileShapeMask.Open | TileShapeMask.Straight | TileShapeMask.Corner | TileShapeMask.End, CellCoverage.Center | CellCoverage.Down, true));
        }
        this.BuildPrefab(candidates, Random.Range(parameters.minMax[0].x, parameters.minMax[0].z + 1));
    }

    public void BuildPrefab(List<Cell> cells, int minMax)
    {
        for (int i = 0; i < minMax; ++i)
        {
            Cell candidate = cells[i];
            Object.Instantiate(ObjectCache.Objects["qMarkSpringPre"], candidate.FloorWorldPosition, Quaternion.identity);
        }
    }
}
