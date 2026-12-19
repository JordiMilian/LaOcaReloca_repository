using System.Collections;
using UnityEngine;
[CreateAssetMenu(menuName = "TileProfile/EndSynergy/Investor", fileName = "Tile_Investor")]
public class Tile_OnCrossedAddEndTileDamage : TileInfo
{
    [SerializeField] float multiplierOnCrossed = 1.1f;
    [SerializeField] float multiplierOnLanded = 2f;
    public override IEnumerator OnPlayerStepped()
    {
        yield return base.OnPlayerStepped();
        TileController endTile = BoardController.TilesList[BoardController.TilesList.Count - 1];

        yield return endTile.C_MultiplyBaseDamage(multiplierOnCrossed);
    }
    public override IEnumerator OnPlayerLanded()
    {
        TileController endTile = BoardController.TilesList[BoardController.TilesList.Count - 1];
        yield return  endTile.C_MultiplyBaseDamage(multiplierOnLanded);
        yield return base.OnPlayerLanded();
    }
    public override TileInfo GetCopy()
    {
        Tile_OnCrossedAddEndTileDamage newInfo = (Tile_OnCrossedAddEndTileDamage)CopyBaseStatsIntoOther(new Tile_OnCrossedAddEndTileDamage());
        newInfo.multiplierOnCrossed = multiplierOnCrossed;
        newInfo.multiplierOnLanded = multiplierOnLanded;
        return newInfo;
    }
    public override string GetTooltipText()
    {
        return $"{OnLanded} Multiply the END TILE DMG X{multiplierOnLanded} \n{OnCrossed} Multiply the END TILE DMG X{multiplierOnCrossed}";
    }
}
