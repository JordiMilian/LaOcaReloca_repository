using System.Collections;
using UnityEngine;

public class Toy_PiggyBank : Toy_Info
{
    GameController_Simple game;
    public override string GetTooltipDescription()
    {
        return $"{StringTools.OnReachedEnd} Get money equal to the last diceroll value";
    }

    public override void OnActivatedToy()
    {
        game = GameController_Simple.Instance;
        game.OnReachedEndTile_CardEffects.AddEffect(OnReachedEnd);
    }
    IEnumerator OnReachedEnd()
    {
        game.AddMoney(Dices_Controller.Instance.LastRolledValue);
        yield break;
    }
    public override void OnDeactivatedToy()
    {
        game.OnReachedEndTile_CardEffects.RemoveEffect(OnReachedEnd);
    }
}
