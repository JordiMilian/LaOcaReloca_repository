using UnityEngine;
using System.Collections;
using static StringTools;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
public class Tile_BirdsWatcher : TileInfo
{
    [SerializeField] float dmgPerOca = 2;
    [SerializeField] float dmgOnLandedAdjacentOca = 30;

    public override TileInfo GetCopy()
    {
        Tile_BirdsWatcher newInfo = (Tile_BirdsWatcher)CopyBaseStatsIntoOther(new Tile_BirdsWatcher());
        newInfo.dmgPerOca = dmgPerOca;
        newInfo.dmgOnLandedAdjacentOca = dmgOnLandedAdjacentOca;
        return newInfo;
    }
    public override void EnableExtraLogic()
    { 
        GameController.OnLanded_CardEffects.AddEffect(C_CheckForAdjacentOcas);
    }
    IEnumerator C_CheckForAdjacentOcas(TileController landedTile)
    {
        if( Mathf.Abs(_Controller.indexInBoard - landedTile.indexInBoard) == 1)
        {
            if (landedTile._Info.tileTags.Contains(TileTags.Oca))
            {
                yield return _Controller.C_IncreaseBaseDamage(dmgOnLandedAdjacentOca);
                yield break;
            }
        }
    }

    public override void DisableExtraLogic()
    {
        GameController.OnLanded_CardEffects.RemoveEffect(C_CheckForAdjacentOcas);
    }
    //public override IEnumerator OnPlayerLanded() { yield return base.OnPlayerLanded(); }
   
    public override string GetTooltipText() {
        return $"{OnCustomMessaje("On Landed on Adjacent OCA")} Give this tile {AddDamageString(dmgOnLandedAdjacentOca)}";
    }
}