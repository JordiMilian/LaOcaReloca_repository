using System.Collections;
using System.Linq;
using UnityEngine;

public class Tile_BabyOca : Tile_Oca
{
    [SerializeField] float multiplierOnStepped = 1.5f;
    public override IEnumerator OnPlayerLanded()
    {
        float totalDmg = 0;
        foreach(TileController tile in BoardController.TilesList)
        {
            if(tile == _Controller) { continue; }
            if (tile._Info.tileTags.Contains(TileTags.Oca))
            {
                totalDmg += tile.GetModifiedBaseDamage();
            }
        }
        _Controller.DamagesToDeal.Add(totalDmg);
        yield return base.OnPlayerLanded();
    }
    public override IEnumerator OnPlayerStepped()
    {
       yield return _Controller.C_MultiplyBaseDamage(multiplierOnStepped);
       yield return base.OnPlayerStepped();
    }
    public override TileInfo GetCopy()
    {
        Tile_BabyOca newInfo = (Tile_BabyOca)CopyBaseStatsIntoOther(new Tile_BabyOca());
        newInfo.multiplierOnStepped = multiplierOnStepped;
        return newInfo;
    }
    public override string GetTooltipText()
    {
        return $"{OnCrossed} Multiply this tile DMG X{multiplierOnStepped}" +
            $"\n{OnLanded} Deal the combined DMG of all Ocas";
    }
}
