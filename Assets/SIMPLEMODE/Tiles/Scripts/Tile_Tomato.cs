using UnityEngine;
using System.Collections;
using static StringTools;
public class Tile_Tomato : TileInfo
{
    [SerializeField] int moneyOnEaten = 10, moneyOnRotten = 1;
    [SerializeField] float chanceToSpawnPlant = .5f;
    //public override IEnumerator OnPlacedInBoard() { yield return base.OnPlacedInBoard(); }
    //public override IEnumerator OnRemovedFromBoard() { yield return base.OnRemovedFromBoard(); }
    //public override IEnumerator OnPlayerLanded() { yield return base.OnPlayerLanded(); }
    //public override IEnumerator OnPlayerStepped() { yield return base.OnPlayerStepped(); }

    public override TileInfo GetCopy()
    {
        Tile_Tomato newInfo = (Tile_Tomato)CopyBaseStatsIntoOther(new Tile_Tomato());
        newInfo.moneyOnEaten = moneyOnEaten;
        newInfo.moneyOnRotten = moneyOnRotten;
        newInfo.chanceToSpawnPlant = chanceToSpawnPlant;
        return newInfo;
    }
    public override IEnumerator OnPlayerStepped()
    {
        GameController.AddMoney(moneyOnEaten);
        return base.OnPlayerStepped();
    }
    public override string GetTooltipText() 
    {
        return base.GetTooltipText() +
            $"\n{StringTools.OnCrossed} Get +{moneyOnEaten} money";
    }
}