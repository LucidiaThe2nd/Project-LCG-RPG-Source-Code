using UnityEngine;

public abstract class BaseFinitePlayerMoveState
{
    protected readonly ICameraService iCS;

    protected readonly PlayerMovementHandler movementHandler;
    protected readonly PlayerSettingsSO playerSettings;

    public BaseFinitePlayerMoveState(PlayerMovementHandler movementHandler,
                                     ICameraService iCS,
                                     PlayerSettingsSO playerSettings)
    {
        this.iCS = iCS;

        this.movementHandler = movementHandler;
        this.playerSettings = playerSettings;
    }

    public abstract void Enter();
    public abstract void Update();
    public abstract void FixedUpdate();
    public abstract void Exit();
    
    public virtual void LateUpdate() {}

    protected float GetTargetAngle()
    {
        return Mathf.Atan2(movementHandler.MoveValue.x, movementHandler.MoveValue.y) * Mathf.Rad2Deg + iCS.CameraAngleY(true);
    }

    // Added in case
    protected bool InTargetMagnitudeSquared()
        => movementHandler.MoveValue.sqrMagnitude > playerSettings.Movement.TargetMoveMagnitude;

    protected bool InTargetMagnitude()
        => movementHandler.MoveValue.magnitude > playerSettings.Movement.TargetMoveMagnitude;

    // Added in case
    protected bool InRunMagnitudeSquared()
        => movementHandler.MoveValue.sqrMagnitude > playerSettings.Movement.RunMagnitude;

    protected bool InRunMagnitude()
        => movementHandler.MoveValue.magnitude > playerSettings.Movement.RunMagnitude;

    // Added in case
    protected bool InWalkMagnitudeSquared()
        => !InRunMagnitudeSquared() && InTargetMagnitudeSquared();

    protected bool InWalkMagnitude()
        => !InRunMagnitude() && InTargetMagnitude();
}