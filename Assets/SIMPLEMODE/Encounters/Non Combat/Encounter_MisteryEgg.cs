using System.Collections;
using UnityEngine;

public class Encounter_MisteryEgg : Encounter_FreePick_Tile
{
    [SerializeField] TileConfig misteryEgg_Config;

    public override TileConfig GetTileToSpawn()
    {
        return misteryEgg_Config;
    }

    public override string GetTooltipDescription()
    {
        return "Free Egg";
    }

    public override bool MeetsRequirementsToSpawn()
    {
        Board_Controller_simple board = GameController_Simple.Instance.BoardController;
        foreach(TileController tile in board.TilesList)
        {
            if (tile._Info is Tile_MisteryEgg || tile._Info is Tile_BabyOca) { return false; }
        }
        return true;
    }
}
