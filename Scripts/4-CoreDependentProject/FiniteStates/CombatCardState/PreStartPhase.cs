using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class PreStartPhase : FiniteCombatState
{
    private readonly ISceneServiceManageable iSSM;

    public PreStartPhase(IProjectGameServiceFiniteManageable iGSFM,
                         ICombatServiceManageable iCSM,
                         ISceneServiceManageable iSSM,
                         float duration = 0)
        : base(iGSFM, iCSM, duration)
    {
        this.iSSM = iSSM;
    }

    public override void Enter()
    {
        iGSFM.EnterCombatStateEnum(EnumCombatState.PreStart);
        currentDuration = defaultPhaseDuration;

        new SceneSetupBuilder()
            .SetLoadSceneMode(LoadSceneMode.Single)
            .SetSceneData(iCSM.CombatServiceSettingsSO.CombatScene)
            .SetLoadingPage(iCSM.CombatServiceSettingsSO.EnterCombatLoadingPage)
            .InitiateSceneLoad();
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
        currentDuration = 0f;
    }

    public override void Update()
    {
        if (iSSM.CurrentSceneData != iCSM.CombatServiceSettingsSO.CombatScene) return;

        iCSM.ChangeCombatState(EnumCombatState.Start);
    }
}