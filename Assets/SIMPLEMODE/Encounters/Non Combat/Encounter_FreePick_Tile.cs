using System.Collections;
using UnityEngine;
using UnityEngine.Splines.ExtrusionShapes;

public abstract class Encounter_FreePick_Tile : Encounter
{
    [SerializeField] FreePick freePick;
    [HideInInspector] protected TileController spawnedTile;
    Board_Controller_simple board;

    public abstract TileConfig GetTileToSpawn();
    public override IEnumerator OnEncounterEnter()
    {
        yield return base.OnEncounterEnter();
        board = GameController_Simple.Instance.BoardController;
        if (!board.isBoardAssembled)
        {
            yield return board.C_AsembleBoard();
        }
        if (freePick == null) { freePick = transform.GetComponentInChildren<FreePick>(); }
        spawnedTile = freePick.SpawnTile(GetTileToSpawn());
        spawnedTile.OnAddedToBoard.AddListener(OnPickedFreePick);

        Dices_Controller dices = Dices_Controller.Instance;
        dices.Button_Rolldices.onClick.AddListener(OnSkipped);
        dices.SetMainButtonText("SKIP");
        dices.Button_Rolldices.interactable = true;
    }

    public virtual void OnPickedFreePick()
    {
        spawnedTile.OnAddedToBoard.RemoveListener(OnPickedFreePick);
        GameController_Simple.Instance.ChangeGameState(GameState.EncountersTransition);
    }
    public virtual void OnSkipped()
    {
        Destroy(spawnedTile.gameObject);
        GameController_Simple.Instance.ChangeGameState(GameState.EncountersTransition);
    }
}
