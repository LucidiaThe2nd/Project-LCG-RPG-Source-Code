using System;
using Unity.Cinemachine;
using UnityEngine;

// Class Name: Selected Card Handler UI
// Description: Displays and manages the UI handler for the currently selected attack card.
// Responsibilities:
// - Tracks the selected card and active player.
// - Positions the UI handler against the active game camera.
// - Dispatches card movement and play actions.
// Interfaces: None
public class SelectedCardHandlerUI : MonoBehaviour
{
    #region Fields
    private ICameraService iCS;
    private Camera mainCamera;
    private IPlayer player;

    private IEntityService iES;
    private IProjectGameService iGS;
    private IProjectUIServiceManageable iUISM;

    [Header("SO References")]
    [SerializeField] PlayerDebugHelperSO playerDebugHelper;

    [Header("Components")]
    [SerializeField] RectTransform handlerRectTransform;
    [SerializeField] GameObject rootObject;
    [SerializeField] GameObject debugRoot;

    [Header("Debug: Current Values")]
    [SerializeField] AttackCardHandler selectedCard;
    #endregion

    #region Unity Lifecycle Method
    private void Awake()
    {
        iCS = GameServices.Get<ICameraService>();
        mainCamera = iCS.CurrentMainCamera;
        iES = GameServices.Get<IEntityService>();
        iGS = GameServices.Get<IProjectGameService>();
        iUISM = GameServices.Get<IProjectUIServiceManageable>();

        iUISM.SetSelectedCardHandler(this);

        rootObject.SetActive(false);
        debugRoot.SetActive(false);

        SubEvents();
    }

    private void OnEnable()
    {
        HandlePlayerChanged(iES.IPlayer);
    }

    private void OnDestroy()
    {
        UnsubEvents();

        iUISM.SetSelectedCardHandler(null);
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);
        iCS.OnMainCameraChanged += HandleMainCameraChanged;

        iES.OnPlayerChanged += HandlePlayerChanged;

        iGS.OnEnterCombatState += HandleCombatStateChange;
    }

    void UnsubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);
        iCS.OnMainCameraChanged -= HandleMainCameraChanged;

        iES.OnPlayerChanged -= HandlePlayerChanged;

        iGS.OnEnterCombatState -= HandleCombatStateChange;
    }
    #endregion

    #region Event Callbacks
    void HandleCameraUpdated(CinemachineBrain brain)
    {
        if (selectedCard != null && mainCamera != null)
        {
            handlerRectTransform.position = mainCamera.WorldToScreenPoint(selectedCard.GetEdge(CardEdge.Top));
        }
    }

    void HandleMainCameraChanged(Camera incomingCamera)
    {
        mainCamera = incomingCamera;

        if (selectedCard != null && incomingCamera != null)
        {
            handlerRectTransform.position = incomingCamera.WorldToScreenPoint(selectedCard.GetEdge(CardEdge.Top));
        }
    }

    void HandleCombatStateChange(EnumCombatState state)
    {
        rootObject.SetActive(false);
    }

    void HandlePlayerChanged(IPlayer newPlayer)
    {
        if (player != null)
        {
            // Player Events unsubscriptions go here
        }

        player = newPlayer;

        if (player != null)
        {
            // Player Events subscriptions go here
        }
    }
    #endregion

    #region Public Methods
    public void SetSelectedCard(AttackCardHandler referenceCard)
    {
#if UNITY_EDITOR
        if (playerDebugHelper.AllowMoveCardOptions)
            debugRoot.SetActive(true);
        else
            debugRoot.SetActive(false);
#endif

        if (referenceCard != null)
        {
            if (referenceCard.CurrentSelectType == AttackCardSelectType.OnHand)
            {
                rootObject.SetActive(true);
            }
            else if (referenceCard.CurrentSelectType == AttackCardSelectType.Attack || 
                     referenceCard.CurrentSelectType == AttackCardSelectType.Evade   )
            {
                rootObject.SetActive(false);
            }
        }
        else
        {
            rootObject.SetActive(false);
        }

        selectedCard = referenceCard;
    }

    public void B_SetCardHitting()
    {
        player.SendCardToPlay(selectedCard, AttackCardSelectType.Attack);
        SetSelectedCard(null);
    }

    public void B_SetCardEvading()
    {
        player.SendCardToPlay(selectedCard, AttackCardSelectType.Evade);
        SetSelectedCard(null);
    }
 
    public void B_RemoveCard()
    {
        player.RemoveCard(selectedCard.AttackCardData);
        SetSelectedCard(null);
    }

    public void B_MoveCardDiscard()
    {
        player.MoveCard(selectedCard.AttackCardData, CardMoveMethod.FromHandToDiscard);
        SetSelectedCard(null);
    }

    public void B_MoveCardExhaust()
    {
        player.MoveCard(selectedCard.AttackCardData, CardMoveMethod.FromHandToExhaust);
        SetSelectedCard(null);
    }
    #endregion
}