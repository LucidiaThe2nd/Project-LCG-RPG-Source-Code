using UnityEngine;

// Class Name: Finite Combat State
// Description: Provides shared state-machine behavior for combat phases and manages
//              phase duration and activation.
// Responsibilities:
// - Stores phase duration and finite-state dependencies.
// - Starts and exits combat phases.
// - Updates each phase through the state-machine lifecycle.

public abstract class FiniteCombatState
{
    protected IProjectGameServiceFiniteManageable iGSFM;
    protected ICombatServiceManageable iCSM;


    protected readonly float defaultPhaseDuration = 0f;

    protected bool useDefaultDuration = true;
    protected float currentDuration = 0f;

    public FiniteCombatState(IProjectGameServiceFiniteManageable iGSFM, ICombatServiceManageable iCSM, float duration = 0f)
    {
        this.iGSFM = iGSFM;
        this.iCSM = iCSM;
        defaultPhaseDuration = duration;

        LogUtilities.Assert(this.iGSFM != null, "GameServices is null.", GetType().Name);
        LogUtilities.Assert(this.iCSM != null, "CombatServices is null.", GetType().Name);
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void Exit();
}
