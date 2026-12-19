using NUnit.Framework;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Encounter_ReplaceOca : Encounter_FreePick_Tile
{
    [SerializeField] ProfilesGroup ocasGroup;
    public override TileConfig GetTileToSpawn()
    {
        return ocasGroup.GetRandomProfile();
    }
    public override void OnPickedFreePick()
    {
        List<TileController> ocasList = new();
        Board_Controller_simple board = GameController_Simple.Instance.BoardController;

        foreach (TileController tile in board.TilesList)
        {
            if(tile == spawnedTile) { continue; }
            if(tile._Info is Tile_BabyOca) { continue; }
            if (tile._Info.tileTags.Contains(TileTags.Oca))
            {
                ocasList.Add(tile);
            }
        }
        if(ocasList.Count > 0)
        {
            StartCoroutine(removeTileAndDelay());
        }

        IEnumerator removeTileAndDelay()
        {
            int randomIndex = Random.Range(0, ocasList.Count);
            yield return (board.C_RemoveTile(ocasList[randomIndex].indexInBoard));
            Debug.Log("Removed oca in index " + ocasList[randomIndex].indexInBoard);

            base.OnPickedFreePick();
        }
    }
    public override string GetTooltipDescription()
    {
        return "Get this Oca -> loose a random Oca";
    }

    public override bool MeetsRequirementsToSpawn()
    {
        return true;
    }

}
