using System;
using UnityEngine;

public class UpkeepPhase : FiniteCombatState
{
    public UpkeepPhase(IProjectGameServiceFiniteManageable iGSFM, ICombatServiceManageable iCSM, float duration = 0f) : base(iGSFM, iCSM, duration) { }

    public override void Enter()
    {
        iGSFM.EnterCombatStateEnum(EnumCombatState.Upkeep);
        currentDuration = defaultPhaseDuration;
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
    }

    public override void Update()
    {
        if (currentDuration <= 0)
        {
            iCSM.ChangeCombatState(EnumCombatState.Action);
        }
        else
        {
            currentDuration -= Time.deltaTime;
        }
    }
}