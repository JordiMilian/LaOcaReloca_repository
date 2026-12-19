using System.Collections;
using UnityEngine;

public class Encounter_Boss_Heal : Encounter_Boss
{
    GameController_Simple game;
    int currentSteps;
    [SerializeField] int stepsToHeal;
    [SerializeField] float percentToHeal = 10;

    public override void ActivateSpecialBossEffect()
    {
        base.ActivateSpecialBossEffect();

        game = GameController_Simple.Instance;

        game.OnSteppedDiceRoll_CardEffects.AddEffect(OnSteppedTile);
    }
    IEnumerator OnSteppedTile(TileController steppedTile)
    {
        currentSteps++;
        if(currentSteps >= stepsToHeal)
        {
            currentSteps = 0;
            float amountToHeal = game.Enemy_MaxHP * (percentToHeal / 100);
            yield return game.C_DealDamage(-amountToHeal);
        }
    }
    public override void DeactivateSpecialBossEffect()
    {
        base.DeactivateSpecialBossEffect();
        game.OnSteppedDiceRoll_CardEffects.RemoveEffect(OnSteppedTile);
    }

    public override string GetTooltipDescription()
    {
        return $"Heals {percentToHeal}% of HP every {stepsToHeal} steps";
    }


}
