
using UnityEngine;

[System.Serializable]
public class PlayerMovementSettings
{
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float walkSpeed = 5f;
    [SerializeField] float turnSpeed = 0.1f;
    [SerializeField] float targetMoveMagnitude = 0.1f;
    [SerializeField] float runMagnitude = 0.6f;
    [SerializeField] float maxWalkCheck = 0.1f;

    public float MoveSpeed => moveSpeed;
    public float WalkSpeed => walkSpeed;
    public float TurnSpeed => turnSpeed;
    public float TargetMoveMagnitude => targetMoveMagnitude;
    public float RunMagnitude => runMagnitude;
    public float MaxWalkCheck => maxWalkCheck;
}