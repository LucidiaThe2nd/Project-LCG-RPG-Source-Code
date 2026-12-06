using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: Player Interact Handler
// Description: Finds nearby interactables and prioritizes the nearest target.
// Responsibilities:
// - Scans the player's interaction radius without per-frame overlap allocations.
// - Maintains a unique list of nearby interactables.
// - Invokes the current interactable when requested.
// Interfaces: None

// TODO: <Priority = Medium> Filter nearby interactables by the player's forward-facing
//       view cone as well as the interaction radius.

public class PlayerInteractHandler : PlayerHandlerBase
{
    public Func<Transform> GetPlayerTransform;
    public Func<IPlayer> GetPlayerContext;

    #region Fields

    private readonly List<IInteractable> interactables = new();
    private Collider[] hitBuffer;

    private readonly HashSet<GameObject> currentGameObjects = new();
    private readonly HashSet<GameObject> previousGameObjects = new();
    #endregion

    #region Class Only Properties
    public IInteractable CurrentInteractable => interactables.Count > 0 ? interactables[0] : null;
    public IReadOnlyList<IInteractable> Interactables => interactables;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        hitBuffer = new Collider[playerSettings.Interact.InitialHitBuffer];
    }

    private void Update()
    {
        FindInteractables();
    }
    #endregion

    #region Public Methods
    public void Interact()
    {
        IInteractable interactable = CurrentInteractable;
        if (interactable != null &&
            interactable.transform != null &&
            interactable.IsInteractable)
        {
            interactable.Interact(GetPlayerContext());
        }
    }
    #endregion

    #region Private Methods
    void FindInteractables()
    {
        Transform playerTransform = GetPlayerTransform != null ? GetPlayerTransform() : transform;
        if (playerTransform == null)
            playerTransform = transform;

        currentGameObjects.Clear();
        int hitCount = GetHitCount(playerTransform.position);

        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = hitBuffer[i];
            if (hit == null)
                continue;

            IInteractable interactable = hit.GetComponentInParent<IInteractable>();
            if (interactable == null ||
                interactable.transform == null ||
                !interactable.IsInteractable)
            {
                continue;
            }

            GameObject interactableObject = interactable.transform.gameObject;
            if (!currentGameObjects.Add(interactableObject))
                continue;

            if (!previousGameObjects.Contains(interactableObject) ||
                !ContainsInteractable(interactableObject))
            {
                interactables.Add(interactable);
            }
        }

        for (int i = interactables.Count - 1; i >= 0; i--)
        {
            Transform interactableTransform = interactables[i]?.transform;
            if (interactableTransform == null ||
                !currentGameObjects.Contains(interactableTransform.gameObject))
            {
                interactables.RemoveAt(i);
            }
        }

        SortInteractables(playerTransform.position);

        previousGameObjects.Clear();
        previousGameObjects.UnionWith(currentGameObjects);
    }

    int GetHitCount(Vector3 position)
    {
        int hitCount = Physics.OverlapSphereNonAlloc(position,
                                                     playerSettings.Interact.InteractionRadius,
                                                     hitBuffer,
                                                     playerSettings.Interact.InteractableLayer,
                                                     QueryTriggerInteraction.Collide);

        if (hitCount < hitBuffer.Length)
            return hitCount;

        // The non-allocating query may be truncated when the reusable buffer fills.
        Collider[] allHits = Physics.OverlapSphere(position,
                                                   playerSettings.Interact.InteractionRadius,
                                                   playerSettings.Interact.InteractableLayer,
                                                   QueryTriggerInteraction.Collide);

        if (allHits.Length >= hitBuffer.Length)
        {
            int expandedSize = Math.Max(hitBuffer.Length * 2, allHits.Length + 1);
            Array.Resize(ref hitBuffer, expandedSize);
        }

        Array.Copy(allHits, hitBuffer, allHits.Length);
        return allHits.Length;
    }

    bool ContainsInteractable(GameObject gameObject)
    {
        for (int i = 0; i < interactables.Count; i++)
        {
            Transform interactableTransform = interactables[i]?.transform;
            if (interactableTransform != null && interactableTransform.gameObject == gameObject)
                return true;
        }

        return false;
    }

    void SortInteractables(Vector3 playerPosition)
    {
        // Selection sort places the nearest remaining interactable at each index.
        // Squared distances preserve ordering without computing square roots.
        for (int i = 0; i < interactables.Count - 1; i++)
        {
            int nearestIndex = i;
            float nearestDistance = (interactables[i].transform.position - playerPosition).sqrMagnitude;

            for (int j = i + 1; j < interactables.Count; j++)
            {
                float distance = (interactables[j].transform.position - playerPosition).sqrMagnitude;
                if (distance < nearestDistance)
                {
                    nearestIndex = j;
                    nearestDistance = distance;
                }
            }

            if (nearestIndex != i)
            {
                IInteractable nearestInteractable = interactables[nearestIndex];
                interactables[nearestIndex] = interactables[i];
                interactables[i] = nearestInteractable;
            }
        }
    }
    #endregion
}
