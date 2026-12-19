using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(menuName = "TileProfile/EmptySynergy/MrBeast", fileName = "Tile_BloomingEmpty")]
public class Tile_BloomingEmpty : TileInfo
{
    [SerializeField] int addedDamageToEmptyTiles = 2;

    public override IEnumerator OnPlayerLanded()
    {
        foreach(TileController tile in BoardController.TilesList)
        {
            if(tile._Info.tileTags.Contains(TileTags.Empty))
            {
                yield return tile.C_IncreaseBaseDamage(addedDamageToEmptyTiles);
                yield return new WaitForSeconds(0.1f);
            }
        }
        yield return base.OnPlayerLanded();
    }
    public override IEnumerator OnPlayerStepped()
    {
        TileController randomEmpty = MathJ.GetRandomTileInBoardWithTag(TileTags.Empty, _Controller, true);

        if(randomEmpty != null)
        {
            yield return randomEmpty.C_IncreaseBaseDamage(addedDamageToEmptyTiles);
        }

        yield return base.OnPlayerStepped();
    }
    public override string GetTooltipText()
    {
        return $"{OnLanded} Increase by {MathJ.AddDamage(addedDamageToEmptyTiles)} ALL EMPTY TILES \n{OnCrossed} Increase by {MathJ.AddDamage(addedDamageToEmptyTiles)} 1 RANDOM EMPTY TILE";
    }

    public override TileInfo GetCopy()
    {
        Tile_BloomingEmpty newInfo = (Tile_BloomingEmpty)CopyBaseStatsIntoOther(new Tile_BloomingEmpty());
        newInfo.addedDamageToEmptyTiles = addedDamageToEmptyTiles;
        return newInfo;
    }
}
