using System.Collections;
using UnityEngine;

public class Tile_MisteryEgg : TileInfo
{
    [SerializeField] int requieredStepsToCrack = 10;
    int currentStepsToCrack = 0;
    [SerializeField] TileConfig chickenTile;
    bool spawnChicken = false;
    public override IEnumerator OnTileFinished()
    {
        yield return base.OnTileFinished();
        if (spawnChicken)
        {
            Board_Controller_simple board = GameController_Simple.Instance.BoardController;

            TileController chickenController = TilesFactory.instance.InstantiateTileFromConfig(chickenTile);
            
            yield return board.C_AddNewTile(chickenController, _Controller.indexInBoard);
            yield return board.C_RemoveTile(_Controller.indexInBoard);
        }
    }
    public override IEnumerator OnPlayerLanded()
    {
        currentStepsToCrack++;
        if (currentStepsToCrack >= requieredStepsToCrack)
        {
            spawnChicken = true;
        }
        yield  return base.OnPlayerLanded();
        
    }
    public override IEnumerator OnPlayerStepped()
    {
        yield return base.OnPlayerStepped();
        tileMovement.shakeTile(Intensity.low);
        currentStepsToCrack++;
        if(currentStepsToCrack >= requieredStepsToCrack)
        {
            spawnChicken = true;
        }
    }
    public override TileInfo GetCopy()
    {
        Tile_MisteryEgg newInfo = (Tile_MisteryEgg)CopyBaseStatsIntoOther(new Tile_MisteryEgg());
        newInfo.requieredStepsToCrack = requieredStepsToCrack;
        newInfo.chickenTile = chickenTile;
        return newInfo;
    }
    public override string GetTooltipText()
    {
        return $"Just an egg";
    }
}
