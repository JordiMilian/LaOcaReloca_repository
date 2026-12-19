using System.Collections;
using UnityEngine;

public class TIle_ExtraSteps : TileInfo
{
    [SerializeField] int extraStepsOnCrossed = 2;
    public override IEnumerator OnPlayerStepped()
    {
        GameController.remainingStepsToTake += extraStepsOnCrossed;
        Dices_Controller.Instance.LastRolledValue += extraStepsOnCrossed;
        GameController.UpdateLandingTile();
        yield return _Controller.C_TriggerTile();

        yield return base.OnPlayerStepped();
    }
    public override TileInfo GetCopy()
    {
        TIle_ExtraSteps newInfo = (TIle_ExtraSteps)CopyBaseStatsIntoOther(new TIle_ExtraSteps());
        newInfo.extraStepsOnCrossed = extraStepsOnCrossed;
        return newInfo;
    }
    public override string GetTooltipText()
    {
        return $"{StringTools.OnCrossed}Get {extraStepsOnCrossed} additional steps";
    }
}
