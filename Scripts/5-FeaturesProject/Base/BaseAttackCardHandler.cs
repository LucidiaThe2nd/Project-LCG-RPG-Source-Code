using UnityEngine;

public abstract class BaseAttackCardHandler : MonoBehaviour
{
    [Header("Attack Dots")]
    [SerializeField] protected SpriteRenderer aTKDot1;
    [SerializeField] protected SpriteRenderer aTKDot2;
    [SerializeField] protected SpriteRenderer aTKDot3;
    [SerializeField] protected SpriteRenderer aTKDot4;
    [SerializeField] protected SpriteRenderer aTKDot5;

    [Header("Evade Dots")]
    [SerializeField] protected SpriteRenderer eVADot1;
    [SerializeField] protected SpriteRenderer eVADot2;
    [SerializeField] protected SpriteRenderer eVADot3;
    [SerializeField] protected SpriteRenderer eVADot4;
    [SerializeField] protected SpriteRenderer eVADot5;

    [Header("Card Face Sprite")]
    // Sprite Renderer Components
    [SerializeField] protected SpriteRenderer frontFace;
    [SerializeField] protected SpriteRenderer backFace;
}