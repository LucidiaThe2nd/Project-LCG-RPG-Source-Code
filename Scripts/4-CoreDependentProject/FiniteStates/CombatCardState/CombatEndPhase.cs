using UnityEngine;

public class CombatEndPhase : FiniteCombatState
{
    private readonly ISceneServiceManageable iSSM;
    private readonly IUIServiceManageable iUISM;

    public CombatEndPhase(IProjectGameServiceFiniteManageable iGSFM,
                          ICombatServiceManageable iCSM,
                          ISceneServiceManageable iSSM,
                          IUIServiceManageable iUISM,
                          float duration = 0)
        : base(iGSFM, iCSM, duration)
    {
        this.iSSM = iSSM;
        this.iUISM = iUISM;
    }

    public override void Enter()
    {
        iGSFM.EnterCombatStateEnum(EnumCombatState.CombatEnd);
        currentDuration = defaultPhaseDuration;
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
        currentDuration = 0f;
    }

    public override void Update()
    {
        if (currentDuration <= 0)
        {
            iCSM.ChangeCombatState(EnumCombatState.None);
        }
        else
        {
            currentDuration -= Time.deltaTime;
        }
    }
}