using System.Collections.Generic;
using UnityEngine;

// Class Name: Base Interactable
// Description: Defines shared behavior for collider-backed interactable components.
// Responsibilities:
// - Exposes object bounds with a transform-position fallback when no collider is assigned.
// - Declares the metadata and interaction contract required by IInteractable.
// Interfaces: IInteractable

public abstract class BaseInteractable : MonoBehaviour, IInteractable
{
    #region Fields
    [SerializeField] string objectName;
    [SerializeField] string actionText;
    [SerializeField] protected bool isInteractable = true;
    #endregion

    #region Interface Implementation Properties
    public virtual string ObjectName => !string.IsNullOrEmpty(objectName) ? objectName : "Placeholder Name";
    public virtual string ActionText => !string.IsNullOrEmpty(actionText) ? actionText : "Interact with Object";
    public virtual bool IsInteractable => isInteractable;
    #endregion

    public virtual Vector3 ObjectTopEdge
        => GetColliderEdge(Vector3.up);
    public virtual Vector3 ObjectBottomEdge
        => GetColliderEdge(Vector3.down);
    public virtual Vector3 ObjectLeftEdge
        => GetColliderEdge(Vector3.left);
    public virtual Vector3 ObjectRightEdge
        => GetColliderEdge(Vector3.right);
    public virtual Vector3 ObjectForwardEdge
        => GetColliderEdge(Vector3.forward);
    public virtual Vector3 ObjectBackEdge
        => GetColliderEdge(Vector3.back);
    public virtual Vector3 ObjectCenter
        => GetColliderEdge(Vector3.zero);

    [SerializeField] protected Collider interactableCollider;

    public void Interact(IPlayer player)
    {
        OnInteract(player);
        LogUtilities.Log($"Interact with {ObjectName} with Action '{ActionText}'", GetType().Name, gameObject, transform.position);
    }

    protected abstract void OnInteract(IPlayer player);

    Vector3 GetColliderEdge(Vector3 direction)
    {
        if (interactableCollider == null)
            return transform.position;

        Bounds bounds = interactableCollider.bounds;
        return bounds.center + Vector3.Scale(bounds.extents, direction);
    }
}
