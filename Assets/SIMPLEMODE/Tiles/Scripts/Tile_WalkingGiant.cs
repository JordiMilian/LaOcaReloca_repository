using UnityEngine;
using System.Collections;
using static StringTools;
using System.Linq;
public class Tile_WalkingGiant : TileInfo
{
    [SerializeField] float addedDamageOnStepped = 25;
   public override void EnableExtraLogic()
    { 
        GameController.OnCrossed_CardEffects.AddEffect(OnCrossedTile);
    }
    IEnumerator OnCrossedTile(TileController tile)
    {
        if (tile._Info.genericSkills.Contains(GenericSkills.Disposable))
        {
            yield return _Controller.C_IncreaseBaseDamage(addedDamageOnStepped);
            tileMovement.shakeTile(Intensity.mid);
            yield return new WaitForSeconds(0.3f * GameController.AnimationTimeScale);
        }
    }
   public override void DisableExtraLogic() { GameController.OnCrossed_CardEffects.RemoveEffect(OnCrossedTile); }
   //public override IEnumerator OnPlayerLanded() { yield return base.OnPlayerLanded(); }
   //public override IEnumerator OnPlayerStepped() { yield return base.OnPlayerStepped(); }
   public override string GetTooltipText() { return $"{OnCustomMessaje("ON CROSSED A DISPOSABLE TILE")} Increase this tile {StringTools.AddDamageString(addedDamageOnStepped)}"; }
}