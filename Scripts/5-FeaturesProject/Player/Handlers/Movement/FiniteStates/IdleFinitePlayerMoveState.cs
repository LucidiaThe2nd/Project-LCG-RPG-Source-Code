using UnityEngine;

public class IdleFinitePlayerMoveState : BaseFinitePlayerMoveState
{
    private float currentWalkCheck = 0f;

    public IdleFinitePlayerMoveState(PlayerMovementHandler movementHandler,
                                     ICameraService iCS,
                                     PlayerSettingsSO playerSettings) : 
        base(movementHandler, iCS, playerSettings)
    {
    }

    public override void Enter()
    {
        movementHandler.EnterEnumPlayerMoveState(EnumEntityMoveState.Idle);

        movementHandler.MovePlayer(Vector3.zero);
    }

    public override void Exit()
    {
        currentWalkCheck = 0f;
        movementHandler.ExitEnumPlayerMoveState();
    }

    public override void FixedUpdate()
    {
        
    }

    public override void Update()
    {
        if (InTargetMagnitude())
        {
            if (InRunMagnitude())
            {
                currentWalkCheck = 0f;
                movementHandler.ChangeMoveState(EnumEntityMoveState.Run);
            }
            else if (InWalkMagnitude())
            {
                if (currentWalkCheck < playerSettings.Movement.MaxWalkCheck)
                    currentWalkCheck += Time.deltaTime;
                else
                    movementHandler.ChangeMoveState(EnumEntityMoveState.Walk);
            }
        }
        else
        {
            currentWalkCheck = 0f;
        }
    }
}