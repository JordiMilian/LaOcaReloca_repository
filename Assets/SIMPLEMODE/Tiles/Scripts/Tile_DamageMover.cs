using System.Collections;
using UnityEngine;
using static StringTools;
[CreateAssetMenu(menuName = "TileProfile/DamageMover", fileName = "Tile_DamageMover")]
public class Tile_DamageMover : TileInfo
{
    public override IEnumerator OnPlayerStepped()
    {
        yield return base.OnPlayerStepped();
        TileController tileBehind = BoardController.TilesList[_Controller.indexInBoard - 1];
        if(tileBehind._Info is not Tile_Start)
        {
            TileController tileForward = BoardController.TilesList[_Controller.indexInBoard + 1];
            float damageBehind = tileBehind.GetBaseDamage();
            yield return tileBehind.C_RemoveBaseDamage(damageBehind);
            yield return tileForward.C_IncreaseBaseDamage(damageBehind);
            yield return new WaitForSeconds(0.3f);
        }
    }

    public override string GetTooltipText()
    {
        return $"{OnCrossed} Transfer the damage from the tile behind to the tile forward";
    }
    public override TileInfo GetCopy()
    {
        Tile_DamageMover newInfo = (Tile_DamageMover)CopyBaseStatsIntoOther(new Tile_DamageMover());
        return newInfo;
    }
}
