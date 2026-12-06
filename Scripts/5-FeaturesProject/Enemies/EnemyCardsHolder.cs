using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

public class EnemyCardsHolder : MonoBehaviour
{
    // Dependencies (Pulled)
    private IPoolService iPoS;
    private IProjectGameService iGS;
    private ICombatService iCS;

    // Dependencies (Injected)
    private IEnemy enemy;


    [Header("Dependencies")]
    [SerializeField] GeneralEnemySettingsSO generalEnemySettings;

    [Header("Dependencies (Get)")]
    [SerializeField] EnemyAttackCardPool enemyAttackCardPool;
    public EnemyAttackCardPool EnemyAttackCardPool
    {
        get
        {
            if (enemyAttackCardPool == null)
            {
                enemyAttackCardPool = iPoS.GetPool<EnemyAttackCardPool>();
            }

            return enemyAttackCardPool;
        }
    }

    // List to track active enemy card handlers (similar to CardsHolder)
    [SerializeField] List<EnemyAttackCardHandler> displayedEnemyCards = new();


    #region Unity Methods
    private void Awake()
    {
        iPoS = GameServices.Get<IPoolService>();
        iGS = GameServices.Get<IProjectGameService>();
        iCS = GameServices.Get<ICombatService>();
    }

    private void OnEnable()
    {
        SubEvents();
    }

    private void OnDisable()
    {
        UnsubEvents();
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);

#if UNITY_EDITOR
        generalEnemySettings.OnReflectSettings += ArrangeCardPositions;
#endif
    }

    void UnsubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);

#if UNITY_EDITOR
        generalEnemySettings.OnReflectSettings -= ArrangeCardPositions;
#endif
    }
    #endregion

    #region Event Callbacks
    void HandleCameraUpdated(CinemachineBrain brain)
    {
        if (enemy != null)
        {
            transform.position = enemy.GetColliderTopRightCorner(generalEnemySettings.SetToLocal);
        }
    }
    #endregion

    #region Public Handler Methods
    public void AddCard(EnemyAttackCardData data, IEnemy pEnemy)
    {
        EnemyAttackCardHandler cardHandler = EnemyAttackCardPool.GetCard(data);

        cardHandler.InjectEnemy(enemy);

        cardHandler.transform.SetParent(transform, false);
        displayedEnemyCards.Add(cardHandler);
        cardHandler.transform.localScale = Vector3.zero;
        cardHandler.transform.rotation = Quaternion.identity;

        ArrangeCardPositions();
    }

    public void RemoveCard(EnemyAttackCardData data)
    {
        EnemyAttackCardHandler cardHandler = null;

        foreach (EnemyAttackCardHandler handler in displayedEnemyCards)
        {
            if (handler.EnemyAttackCardData == data)
            {
                cardHandler = handler;
                break;
            }
        }

        if (cardHandler != null)
        {
            displayedEnemyCards.Remove(cardHandler);

            cardHandler.ResetEnemy();
            cardHandler.ReturnCardToPool();
        }

        if (iGS.CombatState != EnumCombatState.Combat)
            ArrangeCardPositions();
    }

    public void SetupCardsHolder(IEnemy pEnemy)
    {
        enemy = pEnemy;
    }

    public void FlipAttackCardsUp()
    {
        foreach (EnemyAttackCardHandler handler in displayedEnemyCards)
        {
            handler.FlipCardUp();
        }
    }

    public void FlipAttackCardsDown()
    {
        foreach (EnemyAttackCardHandler handler in displayedEnemyCards)
        {
            handler.FlipCardDown();
        }
    }

    public void DistributeAttackCards(IReadOnlyList<EnemyAttackCardData> enemyAttackCards)
    {
        foreach (var card in enemyAttackCards)
        {
            foreach (var handler in displayedEnemyCards)
            {
                if (handler.EnemyAttackCardData == card)
                {                    
                    if (iCS.PlayersInCombat.Count == 1)
                    {
                        handler.StartAttackPlayer(iCS.PlayersInCombat[0]);
                    }
                }
            }
        }
    }
    #endregion

    #region Private Methods
    void ArrangeCardPositions()
    {
        SortByCardSelectType(displayedEnemyCards);

        int cardCount = displayedEnemyCards.Count;
        float currentSpacing = generalEnemySettings.SpacesBetweenCards;

        // Set initial X position before going into loop.
        float currentXPos = 0f;

        if (cardCount <= 0) return;

        for (int i = 0; i < cardCount; i++)
        {
            float x = currentXPos;
            float y = 0;
            float z = 0;

            displayedEnemyCards[i].SetTargetLocalPosition(new(x, y, z));
            displayedEnemyCards[i].MoveToTargetLocalPosition();
            displayedEnemyCards[i].SetCardScale(generalEnemySettings.CardScale);

            currentXPos -= currentSpacing;
        }
    }

    void SortByCardSelectType(List<EnemyAttackCardHandler> toSort)
    {
        toSort.Sort((a, b) =>
        {
            int priorityA = GetSelectTypePriority(a.CurrentSelectType);
            int priorityB = GetSelectTypePriority(b.CurrentSelectType);
            return priorityA.CompareTo(priorityB);
        });
    }

    int GetSelectTypePriority(AttackCardSelectType selectType)
    {
        return selectType switch
        {
            AttackCardSelectType.Attack => 0,
            AttackCardSelectType.Evade => 1,
            AttackCardSelectType.OnHand => 2,
            _ => 2
        };
    }
    #endregion
}