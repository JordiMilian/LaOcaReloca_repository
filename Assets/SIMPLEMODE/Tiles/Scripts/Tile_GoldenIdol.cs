using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using static StringTools;
using NUnit.Framework;
using Unity.VisualScripting;
using System.Linq;
public class Tile_GoldenIdol : TileInfo
{
    public int DmgPerRat = 1;
    public float dmgPerMoney = 15;
    public int racoonsToCreate = 2;
    [SerializeField] TileConfig racoonToken_Config;
    //public override IEnumerator OnPlacedInBoard() { yield return base.OnPlacedInBoard(); }
    //public override IEnumerator OnRemovedFromBoard() { yield return base.OnRemovedFromBoard(); }
    public override IEnumerator OnPlayerLanded()
   { 
        yield return base.OnPlayerLanded();
        for (int i = 0; i < racoonsToCreate; i++)
        {
            yield return CreateRandomRacoon();
        }
    }
   public override IEnumerator OnPlayerStepped()
    { 
        
        /*
        int tmpAmount = AmountToTake;
        if(GameController.GetCurrentMoney() < AmountToTake)
        {
            tmpAmount = GameController.GetCurrentMoney();
        }
        GameController.RemoveMoney(tmpAmount);

        List<TileController> tilesAround = MathJ.GetAdjacentTiles(_Controller, 1);
        foreach (TileController tile in tilesAround)
        {
            CoroutineRunner.instance.StartCoroutine( tile.AddBaseDamage(tmpAmount * dmgPerMoney));
        }
        yield return new WaitForSeconds(MessajesManager.instance.GetDurationMultiplier());
        */

        int ratsCount = 0;
        foreach (TileController tile in BoardController.TilesList)
        {
            if (tile._Info.tileTags.Contains(TileTags.Rat)){ ratsCount++; }
        }
        yield return _Controller.C_IncreaseBaseDamage(ratsCount * DmgPerRat);

        yield return base.OnPlayerStepped();

    }
   public override string GetTooltipText() { return $"{OnCrossed} Increase this tile {AddDamageString(DmgPerRat)} for each RAT on board.\n{OnLanded} Spawn {racoonsToCreate} GOLDEN RATS"; }

    IEnumerator CreateRandomRacoon()
    {
        TileController ratTokenController = TilesFactory.instance.InstantiateTileFromConfig(racoonToken_Config);
        ratTokenController.transform.position = _Controller.transform.position;

        int randomIndex = MathJ.GetRandomIndexInBoard(true);
        yield return BoardController.C_AddNewTile(ratTokenController, randomIndex);
    }

    public override TileInfo GetCopy()
    {
        Tile_GoldenIdol newRacoon = (Tile_GoldenIdol)CopyBaseStatsIntoOther(new Tile_GoldenIdol());
        newRacoon.dmgPerMoney = dmgPerMoney;
        newRacoon.racoonToken_Config = racoonToken_Config;
        newRacoon.racoonsToCreate = racoonsToCreate;
        newRacoon.DmgPerRat = DmgPerRat;

        return newRacoon;
    }
}