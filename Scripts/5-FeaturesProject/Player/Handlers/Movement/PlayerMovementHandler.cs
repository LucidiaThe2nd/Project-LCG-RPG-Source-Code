using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

// Class Name: Player Movement Handler
// Description: Receives player movement input and coordinates movement state and
//              movement output for the player prototype.
// Responsibilities:
// - Stores the latest movement input value.
// - Applies movement logic during Unity physics updates.
// - Broadcasts the resulting movement vector.

public class PlayerMovementHandler : PlayerHandlerBase
{
    public Func<Transform> GetPlayerModelTransform;

    #region Fields
    private ICameraService iCS;

    private readonly Dictionary<EnumEntityMoveState, BaseFinitePlayerMoveState> playerFiniteMoveStates = new();

    [Header("Movement Input")]
    [SerializeField] Vector2 moveValue;

    [Header("Current Values")]
    [SerializeField] EnumEntityMoveState currentEnumMoveState;
    [SerializeField] Vector3 currentMoveDirection;

    private BaseFinitePlayerMoveState currentMoveState;
    #endregion

    #region Class Only Properties
    public Vector2 MoveValue => moveValue;
    public EnumEntityMoveState CurrentEnumMoveState => currentEnumMoveState;
    #endregion

    #region Class Only Events
    public event Action<Vector3> OnSendMovement;
    public event Action<Quaternion> OnSendRotate;
    public event Action<Quaternion> OnSendRotateSmooth;
    public event Action<EnumEntityMoveState> OnEnterPlayerMoveState;
    public event Action<EnumEntityMoveState> OnExitPlayerMoveState;
    #endregion

    public float CurrentTurnVelocity { get; set; }

    #region Unity Lifecycle Methods
    private void Awake()
    {
        iCS = GameServices.Get<ICameraService>();

        RegisterState(EnumEntityMoveState.Idle, new IdleFinitePlayerMoveState(this, iCS, playerSettings));
        RegisterState(EnumEntityMoveState.Walk, new WalkFinitePlayerMoveState(this, iCS, playerSettings));
        RegisterState(EnumEntityMoveState.Run, new RunFinitePlayerMoveState(this, iCS, playerSettings));
    }

    private void Start()
    {
        ChangeMoveState(EnumEntityMoveState.Idle);
    }

    private void Update()
    {
        currentMoveState?.Update();
    }

    private void FixedUpdate()
    {
        currentMoveState?.FixedUpdate();
    }

    private void OnDestroy()
    {
        playerFiniteMoveStates.Clear();
    }
    #endregion

    #region Public Methods
    public void ReceiveMoveInput(InputAction.CallbackContext context)
    {
        moveValue = context.ReadValue<Vector2>();
    }

    public void ChangeMoveState(EnumEntityMoveState state)
    {
        if (playerFiniteMoveStates.TryGetValue(state, out var moveState))
        {
            if (currentMoveState == moveState) return;

            currentMoveState?.Exit();
            currentMoveState = moveState;
            currentMoveState.Enter();
        }
    }

    public void EnterEnumPlayerMoveState(EnumEntityMoveState state)
    {
        if (currentEnumMoveState == state) return;

        currentEnumMoveState = state;
        OnEnterPlayerMoveState?.Invoke(currentEnumMoveState);
    }

    public void ExitEnumPlayerMoveState() => OnExitPlayerMoveState?.Invoke(currentEnumMoveState);

    public void RotatePlayerModel(Quaternion rotateValue, bool smooth = false)
    {
        if (smooth)
            OnSendRotateSmooth?.Invoke(rotateValue);
        else
            OnSendRotate?.Invoke(rotateValue);
    }

    public void MovePlayer(Vector3 moveDirection)
    {
        currentMoveDirection = moveDirection;
        OnSendMovement?.Invoke(currentMoveDirection);
    }

    public Transform PlayerModelTransform() => GetPlayerModelTransform?.Invoke();
    #endregion

    #region Private Methods
    void RegisterState(EnumEntityMoveState moveState,
                       BaseFinitePlayerMoveState finiteState)
    {
        if (!playerFiniteMoveStates.ContainsKey(moveState))
            playerFiniteMoveStates.Add(moveState, finiteState);
    }
    #endregion
}
