using UnityEngine;

public class Encounter_IncreaseSelectedTile : Encounter_SelectedTileEffect
{
    [SerializeField] float IncreaseAmount = 50;
    public override string GetMainButtonText()
    {
        return "SELECT";
    }

    public override string GetTooltipDescription()
    {
        return $"Increase selected tile by + {IncreaseAmount}";
    }

    public override bool MeetsRequirementsToSpawn()
    {
        return true;
    }

    public override void OnSelectedTileAction(TileController selectedTile)
    {
       StartCoroutine( selectedTile.C_IncreaseBaseDamage(IncreaseAmount));
        GameController_Simple.Instance.ChangeGameState(GameState.EncountersTransition);
    }
}
