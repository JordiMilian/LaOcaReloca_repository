using UnityEngine;
using System.Collections;
public class Tile_Executioner : TileInfo
{
    //public override void OnPlacedInBoard() { base.OnPlacedInBoard(); }
    //public override void OnRemovedFromBoard() { base.OnRemovedFromBoard(); }

    //public override IEnumerator OnPlayerStepped() { yield return base.OnPlayerStepped(); }
    public int moneyOnLanded = 15;
    public override string GetTooltipText() 
    { return $"{OnLanded} Destroy a random tile and get {moneyOnLanded} coins"; }

    public override IEnumerator OnPlayerLanded()
    {
        yield return base.OnPlayerLanded();

        if (BoardController.TilesList.Count == 3) { yield break; } //if its just this tile + Start + End

        TileController randomTile = MathJ.GetRandomTileInBoard(_Controller, true); ;

        yield return BoardController.C_RemoveTile(randomTile.indexInBoard);

        GameController.AddMoney(moneyOnLanded);
        
    }
    public override TileInfo GetCopy()
    {
        Tile_Executioner newInfo = (Tile_Executioner)CopyBaseStatsIntoOther(new Tile_Executioner());
        newInfo.moneyOnLanded = moneyOnLanded;
        return newInfo;
    }
}