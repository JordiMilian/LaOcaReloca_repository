using UnityEngine;
using System.Collections;
using static StringTools;
public class Tile_testing3 : TileInfo
{
   //public override IEnumerator OnPlacedInBoard() { yield return base.OnPlacedInBoard(); }
   //public override IEnumerator OnRemovedFromBoard() { yield return base.OnRemovedFromBoard(); }
   //public override IEnumerator OnPlayerLanded() { yield return base.OnPlayerLanded(); }
   //public override IEnumerator OnPlayerStepped() { yield return base.OnPlayerStepped(); }
   //public override string GetTooltipText() { }
   public override TileInfo GetCopy()
    {
        Tile_testing3 newInfo = (Tile_testing3)CopyBaseStatsIntoOther(new Tile_testing3());
return newInfo;
    }}