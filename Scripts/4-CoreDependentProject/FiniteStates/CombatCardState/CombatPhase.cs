using System;
using System.Collections;
using UnityEngine;

public class CombatPhase : FiniteCombatState
{
    public event Action OnStartAttack;

    private readonly float timeBeforeAttack = 2f;

    private readonly ICoroutineRunner iCR;

    private readonly WaitForAttacksToFinish waitForAttacksToFinish;

    private Coroutine phaseCondition;

    public CombatPhase(IProjectGameServiceFiniteManageable iGSFM, ICombatServiceManageable iCSM, ICoroutineRunner iCR, float duration = 0) : base(iGSFM, iCSM, duration)
    {
        this.iCR = iCR;

        waitForAttacksToFinish = new(iCSM);
        
        if (duration > 0f)
            timeBeforeAttack = duration;
    }

    public override void Enter()
    {
        iGSFM.EnterCombatStateEnum(EnumCombatState.Combat);

        phaseCondition = iCR.StartCoroutine(WaitUntilAllATKFinished());
    }

    public override void Exit()
    {
        iGSFM.ExitCombatStateEnum();
        phaseCondition = null;
    }

    public override void Update()
    {
        
    }

    IEnumerator WaitUntilAllATKFinished()
    {
        yield return new WaitForSeconds(timeBeforeAttack);

        OnStartAttack?.Invoke();

        yield return waitForAttacksToFinish;

        yield return new WaitForSeconds(timeBeforeAttack);
        
        iCSM.ChangeCombatState(EnumCombatState.Upkeep);
    }
}
