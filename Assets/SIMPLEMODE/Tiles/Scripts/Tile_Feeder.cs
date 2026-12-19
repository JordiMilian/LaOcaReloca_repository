using System.Collections;
using UnityEngine;

public class Tile_Feeder : TileInfo
{
    [SerializeField] float MultiplyAmount = 2;
    [SerializeField] float CrossedDamage = 5;
    public override IEnumerator OnPlayerLanded()
    {
        CrossedDamage *= MultiplyAmount;
        yield return base.OnPlayerLanded();
        
    }
    public override IEnumerator OnTileFinished()
    {
        TileController nextTile = BoardController.TilesList[_Controller.indexInBoard + 1];
        if (nextTile != null)
        {
            yield return nextTile.C_IncreaseBaseDamage(CrossedDamage);
            yield return new WaitForSeconds(0.3f * GameController.AnimationTimeScale);
        }
        yield return base.OnTileFinished();
    }
    public override TileInfo GetCopy()
    {
        Tile_Feeder newInfo = (Tile_Feeder)CopyBaseStatsIntoOther(new Tile_Feeder());
        newInfo.MultiplyAmount = MultiplyAmount;
        newInfo.CrossedDamage = CrossedDamage;
        return newInfo;
    }
    public override string GetTooltipText()
    {
        return $"{OnCrossed} Increase {MathJ.AddDamage(CrossedDamage)} the tile forward \n {OnLanded} Multiply that amount X{MultiplyAmount}";
    }
}
