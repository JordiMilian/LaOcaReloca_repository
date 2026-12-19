using System.Collections;
using UnityEngine;

//This script haurie de heredar de Encounter_FreePick_Tile pero em fa perea
public class Encounter_CursePerMoney : Encounter_FreePick_Tile
{
    [SerializeField] ProfilesGroup PG_Curses;
    [SerializeField] int moneyOnCurse = 15;
    public override void OnPickedFreePick()
    {
        GameController_Simple.Instance.AddMoney(moneyOnCurse);
        base.OnPickedFreePick();
    }

    public override string GetTooltipDescription()
    {
        return $"Take this tile and get {moneyOnCurse} money";
    }

    public override bool MeetsRequirementsToSpawn()
    {
        if(GameController_Simple.Instance.GetCurrentMoney() < 15) { return true; }
        return false;
    }

    public override TileConfig GetTileToSpawn()
    {
        return PG_Curses.GetRandomProfile();
    }
}
