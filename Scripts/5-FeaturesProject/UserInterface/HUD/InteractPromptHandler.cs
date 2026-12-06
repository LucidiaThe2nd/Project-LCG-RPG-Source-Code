using System;
using TMPro;
using Unity.Cinemachine;
using UnityEngine;

// TODO: <Priority = Medium> Handle player replacement and no-player states safely.

// Class Name: Interact Prompt Handler
// Description: Connects the current player's interactable target to the HUD prompt.
// Responsibilities:
// - Tracks player changes and current target availability.
// - Controls the prompt animations.
// Interfaces: None

public class InteractPromptHandler : MonoBehaviour
{
    private enum FollowPromptType
    {
        Current, Previous, Tween
    }

    private IEntityService iES;
    private ICameraService iCS;

    private IInteractable previousInteractable;
    private IInteractable currentInteractable;

    private IPlayer player;

    [SerializeField] UIStandaloneAnimatorGroup animator;

    [SerializeField] TextMeshProUGUI interactPromptText;

    [Header("Current Values")]
    [SerializeField] Camera currentCamera;
    [SerializeField] FollowPromptType followType = FollowPromptType.Previous;

    private void Awake()
    {
        iES = GameServices.Get<IEntityService>();
        iCS = GameServices.Get<ICameraService>();

        SubEvents();
    }

    private void OnEnable()
    {
        HandlePlayerChanged(iES.IPlayer);
        HandleCameraChanged(iCS.CurrentMainCamera);
    }

    private void Update()
    {
        if (currentInteractable != player.CurrentInteractable)
        {
            previousInteractable = currentInteractable;
            currentInteractable = player.CurrentInteractable;

            if (currentInteractable != null)
            {
                animator.StopAnimation();
                followType = FollowPromptType.Current;
                interactPromptText.text = currentInteractable.ActionText;
                animator.OpenAnimation();
            }
            else
            {
                followType = FollowPromptType.Previous;
                animator.CloseAnimation();
            }
        }
    }

    private void OnDestroy()
    {
        UnsubEvents();
    }

    #region Event Subscriptions
    void SubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);

        iCS.OnMainCameraChanged += HandleCameraChanged;

        iES.OnPlayerChanged += HandlePlayerChanged;
    }

    void UnsubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);

        iCS.OnMainCameraChanged -= HandleCameraChanged;

        iES.OnPlayerChanged -= HandlePlayerChanged;
    }

    #endregion

    #region Event Callbacks
    void HandleCameraUpdated(CinemachineBrain brain)
    {
        Vector3 interactablePosition = Vector3.zero;

        switch (followType)
        {
            case FollowPromptType.Current:
                interactablePosition = currentInteractable != null ? currentInteractable.ObjectCenter : Vector3.zero;
                break;
            case FollowPromptType.Previous:
                interactablePosition = previousInteractable != null ? previousInteractable.ObjectCenter : Vector3.zero;
                break;
        }

        Vector2 screenPoint = currentCamera.WorldToScreenPoint(interactablePosition);

        transform.position = screenPoint;
    }

    void HandleCameraChanged(Camera camera)
    {
        currentCamera = camera;
    }

    void HandlePlayerChanged(IPlayer player)
    {
        this.player = player;
    }
    #endregion
}
