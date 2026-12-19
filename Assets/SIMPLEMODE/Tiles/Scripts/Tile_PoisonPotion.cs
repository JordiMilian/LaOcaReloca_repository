using System.Collections;
using UnityEngine;

public class Tile_PoisonPotion : TileInfo
{
    [SerializeField] int poisonOnCrossed;
    [SerializeField] float multiplierOnLanded;
    public override IEnumerator OnPlayerLanded()
    {
        yield return base.OnPlayerLanded();
        GameController.ApplyPoison(GameController.currentPoison);
    }
    public override IEnumerator OnPlayerStepped()
    {
        yield return base.OnPlayerStepped();
        GameController.ApplyPoison(poisonOnCrossed);
    }
    public override TileInfo GetCopy()
    {
        Tile_PoisonPotion newInfo = (Tile_PoisonPotion)CopyBaseStatsIntoOther(new Tile_PoisonPotion());
        newInfo.poisonOnCrossed = poisonOnCrossed;
        newInfo.multiplierOnLanded = multiplierOnLanded;
        return newInfo;
    }

    public override string GetTooltipText()
    {
        return $"{StringTools.OnLanded}Multiply current poison X{multiplierOnLanded}\n{StringTools.OnCrossed}Apply {poisonOnCrossed} poison.";
    }

}
