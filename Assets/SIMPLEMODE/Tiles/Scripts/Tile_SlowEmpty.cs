using System.Collections;
using System.Linq;
using UnityEngine;

public class Tile_SlowEmpty : TileInfo
{
   [SerializeField] float emptiesToTrigger = 20;
    int emptiesCount = 0;
    [SerializeField] float dmgToDeal = 500;

    public override IEnumerator OnPlacedInBoard()
    {
        return base.OnPlacedInBoard();
    }
    public override void EnableExtraLogic()
    {
        base.EnableExtraLogic();
        GameController.OnSteppedDiceRoll_CardEffects.AddEffect(OnStepped);
    }
    public override void DisableExtraLogic()
    {
        base.DisableExtraLogic();
        GameController.OnSteppedDiceRoll_CardEffects.RemoveEffect(OnStepped);
    }
    public override TileInfo GetCopy()
    {
        Tile_SlowEmpty newInfo = (Tile_SlowEmpty)CopyBaseStatsIntoOther(new Tile_SlowEmpty());
        newInfo.emptiesCount = emptiesCount;
        newInfo.emptiesToTrigger = emptiesToTrigger;
        newInfo.dmgToDeal = dmgToDeal;
        return newInfo;
    }
    IEnumerator OnStepped(TileController tile)
    {
        if (tile._Info.tileTags.Contains(TileTags.Empty))
        {
            emptiesCount++;
            if (emptiesCount >= emptiesToTrigger)
            {
                yield return _Controller.C_AcumulateDamage(dmgToDeal);
                emptiesCount = 0;
            }
        }
    }
    public override string GetTooltipText()
    {
        return $"{StringTools.OnCustomMessaje($"On Crossed {emptiesToTrigger} EMPTY tiles")}Deal {dmgToDeal} DMG";
    }
}
