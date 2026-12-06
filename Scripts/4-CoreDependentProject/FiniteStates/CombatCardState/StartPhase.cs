using System;
using UnityEngine;

[Serializable]
public class StartPhase : FiniteCombatState
{
    public StartPhase(IProjectGameServiceFiniteManageable iGSFM, ICombatServiceManageable iCSM, float duration = 0f) : base(iGSFM, iCSM, duration) { }

    public override void Enter()
    {
        if (useDefaultDuration)
        {
            currentDuration = defaultPhaseDuration;
        }

        iGSFM.EnterCombatStateEnum(EnumCombatState.Start);
        
        LogUtilities.Log($"Combat State: {iGSFM.CombatState}", GetType().Name);
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
        useDefaultDuration = true;
    }

    public override void Update()
    {
        LogUtilities.Log($"Start Phase is running.", GetType().Name);

        if (currentDuration > 0)
        {
            LogUtilities.Log($"Combat State: {iGSFM.CombatState}. Currently ticking down.", GetType().Name);

            currentDuration -= Time.deltaTime;
        }
        else if (currentDuration <= 0)
        {
            iCSM.ChangeCombatState(EnumCombatState.Action);
        }
    }

    public void OverrideDuration(float duration)
    {
        currentDuration = duration;
        useDefaultDuration = false;
    }
}
