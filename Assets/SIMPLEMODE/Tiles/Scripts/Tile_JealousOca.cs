using UnityEngine;
using System.Collections;
using static StringTools;
using System.Linq;
public class Tile_JealousOca : Tile_Oca
{
    public override void EnableExtraLogic()
    {
        GameController.OnLanded_CardEffects.AddEffect(OnLandedEffect);
    }
    public override void DisableExtraLogic()
    {
        GameController.OnLanded_CardEffects.RemoveEffect(OnLandedEffect);
    }
    IEnumerator OnLandedEffect(TileController landedTile)
    {
        if (landedTile._Info.tileTags.Contains(TileTags.Oca) && landedTile != _Controller)
        {
            yield return _Controller.C_IncreaseBaseDamage(landedTile.GetBaseDamage());
            yield break;
        }   
    }
   //public override void OnRemovedFromBoard() { base.OnRemovedFromBoard(); }
   //public override IEnumerator OnPlayerLanded() { yield return base.OnPlayerLanded(); }
   //public override IEnumerator OnPlayerStepped() { yield return base.OnPlayerStepped(); }
   public override string GetTooltipText() { return $"{OnLanded} Jump to the next OCA.\n{OnCustomMessaje("ON LANDED ON ANOTHER OCA")} Add that tile's base damage to this tile "; }

}