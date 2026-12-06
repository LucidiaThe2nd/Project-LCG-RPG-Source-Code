using UnityEngine;

[System.Serializable]
public class PlayerInteractSettings
{
    [SerializeField] int initialHitBuffer = 8;
    [SerializeField, Min(0f)] float interactionRadius = 2f;
    [SerializeField] LayerMask interactableLayer;

    public int InitialHitBuffer => initialHitBuffer;
    public float InteractionRadius => interactionRadius;
    public LayerMask InteractableLayer => interactableLayer;
}