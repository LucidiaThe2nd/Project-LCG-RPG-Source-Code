using System.Collections.Generic;
using UnityEngine;

// Class Name: Sample Interactable
// Description: Provides a simple test interactable for scene interaction checks.
// Responsibilities:
// - Exposes configurable target and action labels.
// - Becomes unavailable after it is interacted with.
// Interfaces: IInteractable (inherited through BaseInteractable)

public class SampleInteractable : BaseInteractable
{
    #region Fields
    [Header("Current Values")]
    [SerializeField] float nextInteractTimer = 0f;
    #endregion

    #region Unity Lifecycle Methods
    private void Update()
    {
        if (nextInteractTimer > 0f)
        {
            nextInteractTimer -= Time.deltaTime;
        }
        else
        {
            isInteractable = true;
        }
    }
    #endregion

    #region Interface Implementation Methods
    protected override void OnInteract(IPlayer player)
    {
        isInteractable = false;
        nextInteractTimer = 3f;
    }
    #endregion
}
