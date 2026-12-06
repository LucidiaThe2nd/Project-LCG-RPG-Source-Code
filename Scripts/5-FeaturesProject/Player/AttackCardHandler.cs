using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class AttackCardHandler : BaseAttackCardHandler,
    ISelectHandler, 
    IDeselectHandler, 
    ISubmitHandler, 
    IPointerEnterHandler, 
    IPointerExitHandler, 
    IPointerDownHandler
{
    // Services
    private IGameService iGS;
    private IProjectUIService iUIS;

    // Player Reference
    private IPlayer player;

    private IEnemy currentTargetEnemy;

    private PlayerAttackCardPool playerAttackCardPool;

    public PlayerAttackCardData AttackCardData;
    
    public Func<EnumCombatState> GetEnumCombatState;

    [Header("Components")]
    [SerializeField] BoxCollider boxCollider;
    
    [Header("Debug: Position")]
    [SerializeField] Vector3 holderPositionLocal;

    [Header("Debug: Current Values")]
    [SerializeField] AttackCardSelectType currentSelectType;
    public AttackCardSelectType CurrentSelectType { get => currentSelectType; set => currentSelectType = value; }

    private int localMoveTweenID = -1;
    private int localScaleTweenID = -1;
    private int localRotateTweenID = -1;

    #region Unity Lifecycle Methods
    private void Awake()
    {
        iGS = GameServices.Get<IGameService>();
        iUIS = GameServices.Get<IProjectUIService>();
    }
    #endregion

    // ================================================================================== //

    #region Initialization Methods
    public void Initialize(PlayerAttackCardPool pool)
    {
        playerAttackCardPool = pool;
    }

    public void InjectPlayer(IPlayer pPlayer)
    {
        if (player == null || player != pPlayer)
        {
            player = pPlayer;
        }
    }

    public void ResetPlayer() => player = null;

    public void SetAttackCardData(PlayerAttackCardData attackCardData)
    {
        if (attackCardData != null)
        {
            AttackCardData = attackCardData;
        }

        aTKDot1.enabled = false;
        aTKDot2.enabled = false;
        aTKDot3.enabled = false;
        aTKDot4.enabled = false;
        aTKDot5.enabled = false;

        if (AttackCardData.HitCondi1) aTKDot1.enabled = true;
        if (AttackCardData.HitCondi2) aTKDot2.enabled = true;
        if (AttackCardData.HitCondi3) aTKDot3.enabled = true;
        if (AttackCardData.HitCondi4) aTKDot4.enabled = true;
        if (AttackCardData.HitCondi5) aTKDot5.enabled = true;

        eVADot1.enabled = false;
        eVADot2.enabled = false;
        eVADot3.enabled = false;
        eVADot4.enabled = false;
        eVADot5.enabled = false;

        if (AttackCardData.EvadeCondi1) eVADot1.enabled = true;
        if (AttackCardData.EvadeCondi2) eVADot2.enabled = true;
        if (AttackCardData.EvadeCondi3) eVADot3.enabled = true;
        if (AttackCardData.EvadeCondi4) eVADot4.enabled = true;
        if (AttackCardData.EvadeCondi5) eVADot5.enabled = true;
    }
    #endregion

    // Public Methods (Transform)

    #region Public Methods (Action Phase)
    /// <summary>
    /// Set the local position of the card relative to its current parent.
    /// </summary>
    /// <param name="position">The target position.</param>
    public void SetTargetLocalPosition(Vector3 position)
    {
        holderPositionLocal = position;
    }

    public void SetHoverPosition(Vector3 position)
    {
        Vector3 targetLocalPos = new(holderPositionLocal.x + position.x,
                                     holderPositionLocal.y + position.y,
                                     holderPositionLocal.z + position.z);

        if (localMoveTweenID != -1)
        {
            LeanTween.cancel(localMoveTweenID);
        }

        localMoveTweenID = LeanTween.moveLocal(gameObject, targetLocalPos, 0.2f)
            .setEase(LeanTweenType.easeOutCubic)
            .setOnComplete(() =>
            {
                localMoveTweenID = -1;
            })
            .id;
    }

    public void MoveToTargetLocalPosition()
    {
        // cardTransform.localPosition = holderPositionLocal;

        if (localMoveTweenID != -1)
        {
            LeanTween.cancel(localMoveTweenID);
        }

        localMoveTweenID = LeanTween.moveLocal(gameObject, holderPositionLocal, 0.3f)
            .setEase(LeanTweenType.easeInOutCubic)
            .setOnComplete(() =>
            {
                localMoveTweenID = -1;
            })
            .id;
    }

    public void SetCardScale(Vector3 targetScale, bool isHoverAnimation = false)
    {
        if (localScaleTweenID != -1)
        {
            LeanTween.cancel(localScaleTweenID);
        }
            
        if (!isHoverAnimation)
        {
            localScaleTweenID = LeanTween.scale(gameObject, targetScale, 0.3f)
                .setEase(LeanTweenType.easeInOutCubic)
                .setOnComplete(() =>
                {
                    localScaleTweenID = -1;
                })
                .id;
        }
        else
        {
            localScaleTweenID = LeanTween.scale(gameObject, targetScale, 0.1f)
                .setEase(LeanTweenType.easeOutCubic)
                .setOnComplete(() =>
                {
                    localScaleTweenID = -1;
                })
                .id;
        }
    }

    public void SetCardRotation(Vector3 targetRotation, bool isHoverAnimation = false)
    {
        if (localRotateTweenID != -1)
        {
            LeanTween.cancel(localRotateTweenID);
        }

        if (!isHoverAnimation)
        {
            localRotateTweenID = LeanTween.rotate(gameObject, targetRotation, 0.3f)
                .setEase(LeanTweenType.easeInOutCubic)
                .setOnComplete(() =>
                {
                    localRotateTweenID = -1;

                    if (GetEnumCombatState.Invoke() == EnumCombatState.Action)
                        ToggleCollider(true);
                })
                .id;
        }
        else
        {
            localRotateTweenID = LeanTween.rotate(gameObject, targetRotation, 0.1f)
                .setEase(LeanTweenType.easeOutCubic)
                .setOnComplete(() =>
                {
                    localRotateTweenID = -1;

                    if (GetEnumCombatState.Invoke() == EnumCombatState.Action)
                        ToggleCollider(true);
                })
                .id;
        }
    }
    #endregion

    #region Public Methods (Combat Phase)
    public void StartAttackEnemy(IEnemy target)
    {
        currentTargetEnemy = target;

        localMoveTweenID = LeanTween.move(gameObject,
                                          currentTargetEnemy.transform.position,
                                          0.7f)
            .setOnUpdate((targetVector3) => // On update, card y axis will look at the target enemy
            {
                Vector3 direction = currentTargetEnemy.transform.position - targetVector3;

                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion targetDirection = Quaternion.FromToRotation(Vector3.up, direction);

                    transform.rotation = Quaternion.Slerp(transform.rotation, targetDirection, 5f * Time.deltaTime);
                }
            })
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() =>
            {
                currentTargetEnemy.TakeDamage(AttackCardData, new(AttackCardData.Damage));
                player.MoveCard(AttackCardData, CardMoveMethod.FromHandToDiscard);

                currentTargetEnemy = null;
            })
            .id;

        localScaleTweenID = LeanTween.scale(gameObject, Vector3.one * 0.4f, 0.7f)
            .setEase(LeanTweenType.easeInCirc)
            .id;
    }
    #endregion

    #region Public Methods (Utilities)
    public void ReturnCardToPool()
    {
        // [ ]: <Priority = Low> Play animations before returning to pool

        playerAttackCardPool.ReturnToPool(this);
    }

    public void ToggleCollider(bool toggle)
    {
        boxCollider.enabled = toggle;
    }

    public Vector3 GetEdge(CardEdge edgeType, bool getLocal = false)
    {
        if (boxCollider == null) return getLocal ? Vector3.zero : transform.position;

        Vector3 center = boxCollider.center;
        Vector3 size = boxCollider.size;

        Vector3 localEdge = center;

        switch (edgeType)
        {
            case CardEdge.Top:
                localEdge = center + new Vector3(0, size.y / 2, 0);
                break;
            case CardEdge.Bottom:
                localEdge = center + new Vector3(0, -(size.y / 2), 0);
                break;
            case CardEdge.Left:
                localEdge = center + new Vector3(-(size.x / 2), 0, 0);
                break;
            case CardEdge.Right:
                localEdge = center + new Vector3(size.x / 2, 0, 0);
                break;
        }

        return getLocal ? localEdge : transform.TransformPoint(localEdge);
    }
    #endregion

    // ================================================================================== //

    #region Event Systems Methods
    public void OnPointerEnter(PointerEventData eventData)
    {
        LogUtilities.Log($"Hovering over {gameObject.name}", GetType().Name, gameObject);

        EventSystem.current.SetSelectedGameObject(gameObject);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        LogUtilities.Log($"Stopped hovering over {gameObject.name}", GetType().Name, gameObject);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        SubmitLogic();
    }

    public void OnSelect(BaseEventData eventData)
    {
        iUIS.SelectedCardHandlerUI.SetSelectedCard(this);

        if (currentSelectType == AttackCardSelectType.OnHand)
        {            
            player.CardsHolder.HighlightCard(this);
        }
        else if (currentSelectType == AttackCardSelectType.Attack || currentSelectType == AttackCardSelectType.Evade)
        {
            player.CardsHolder.ArrangeCardPositions();
        }
        
    }

    public void OnDeselect(BaseEventData eventData)
    {
        if (!eventData.selectedObject.TryGetComponent<AttackCardHandler>(out var handler))
            player.CardsHolder.ArrangeCardPositions();
    }

    public void OnSubmit(BaseEventData eventData)
    {
        SubmitLogic();
    }
    #endregion

    // ================================================================================== //

    #region Private Methods
    void SubmitLogic()
    {
        switch (currentSelectType)
        {
            case AttackCardSelectType.Attack:
            case AttackCardSelectType.Evade:
                {
                    player.SendPlayedCardToHand(this, () => { EventSystem.current.SetSelectedGameObject(null); });
                    break;
                }
        }
    }

    void AttackHit()
    {
        
    }
    #endregion
}

public enum AttackCardSelectType
{
    OnHand, Attack, Evade
}