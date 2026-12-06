using System;

[Serializable]
public class ActionPhase : FiniteCombatState
{
    public ActionPhase(IProjectGameServiceFiniteManageable iGSFM, ICombatServiceManageable iCSM, float duration = 0f) : base(iGSFM, iCSM, duration) { }

    public override void Enter()
    {
        iGSFM.EnterCombatStateEnum(EnumCombatState.Action);
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
    }

    public override void Update()
    {
        
    }

}
