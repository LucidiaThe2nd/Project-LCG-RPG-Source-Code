using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup), typeof(Button))]
public class EnterCombatButtonHandler : MonoBehaviour
{
    // TODO: <Priority = High> Integrate the dungeon-exploration HUD with the transition into combat.
    private IProjectGameService iGS;
    private ICombatServiceManageable iCSM;

    [SerializeField, HideInInspector] CanvasGroup canvasGroup;
    [SerializeField, HideInInspector] Button button;

    #region Unity Methods
    private void Awake()
    {
        iGS = GameServices.Get<IProjectGameService>();
        iCSM = GameServices.Get<ICombatServiceManageable>();

        SubEvents();
    }

    private void OnEnable()
    {
        HandleCombatStateChange(iGS.CombatState);
    }

    private void OnDestroy()
    {
        UnsubEvents();
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        iGS.OnEnterCombatState += HandleCombatStateChange;
    }

    void UnsubEvents()
    {
        iGS.OnEnterCombatState -= HandleCombatStateChange;
    }

    #endregion

    #region Button Methods
    public void B_EnterCombat()
    {
        iCSM.EndActionState();
    }
    #endregion

    #region Event Callbacks
    void HandleCombatStateChange(EnumCombatState state)
    {
        if (state == EnumCombatState.Action)
        {
            canvasGroup.alpha = 1f;
            button.interactable = true;
        }
        else
        {
            canvasGroup.alpha = 0f;
            button.interactable = false;
        }
    }
    #endregion

#if UNITY_EDITOR
    #region Editor Methods
    private void OnValidate()
    {
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        if (button == null) button = GetComponent<Button>();
    }
    #endregion    
#endif    
}
