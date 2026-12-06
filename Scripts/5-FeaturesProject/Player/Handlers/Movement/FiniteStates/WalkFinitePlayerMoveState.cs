using UnityEngine;

public class WalkFinitePlayerMoveState : BaseFinitePlayerMoveState
{
    public WalkFinitePlayerMoveState(PlayerMovementHandler movementHandler,
                                     ICameraService iCS,
                                     PlayerSettingsSO playerSettings) : 
        base(movementHandler, iCS, playerSettings)
    {
    }

    public override void Enter()
    {
        movementHandler.EnterEnumPlayerMoveState(EnumEntityMoveState.Walk);
    }

    public override void Exit()
    {
        movementHandler.ExitEnumPlayerMoveState();
    }

    public override void FixedUpdate()
    {
        // Programmers: Lowered the priority as it is not the current agenda
        // TODO: <Priority = Medium> Add slope detection to this state-specific movement.
        if (movementHandler.MoveValue.sqrMagnitude == 0)
            return;

        float targetAngle = GetTargetAngle();
        Quaternion targetRotate = Quaternion.Euler(0, targetAngle, 0);

        movementHandler.RotatePlayerModel(targetRotate);

        Transform playerModel = movementHandler.PlayerModelTransform();
        if (playerModel != null)
        {
            float turnVelocity = movementHandler.CurrentTurnVelocity;
            float smoothAngle = Mathf.SmoothDampAngle(playerModel.eulerAngles.y,
                                                      targetAngle,
                                                      ref turnVelocity,
                                                      playerSettings.Movement.TurnSpeed);

            movementHandler.CurrentTurnVelocity = turnVelocity;
            movementHandler.RotatePlayerModel(Quaternion.Euler(0, smoothAngle, 0), true);
        }

        Vector3 targetMoveDirection = targetRotate * Vector3.forward;
        movementHandler.MovePlayer(targetMoveDirection.normalized * playerSettings.Movement.WalkSpeed);
    }

    public override void Update()
    {
        if (InTargetMagnitude())
        {
            if (InRunMagnitude())
                movementHandler.ChangeMoveState(EnumEntityMoveState.Run);
        }
        else
        {
            movementHandler.ChangeMoveState(EnumEntityMoveState.Idle);
        }
    }
}