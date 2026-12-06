using System;
using UnityEngine;

public class EnemyAttackCardHandler : BaseAttackCardHandler
{
    private EnemyAttackCardPool enemyAttackCardPool;

    public Func<EnemyAttackOptions, EnemyAttackData> GetAttackData;

    public EnemyAttackCardData EnemyAttackCardData;

    private IPlayer currentTargetPlayer;

    private IEnemy enemy;

    [Header("Components")]
    [SerializeField] Transform rootTransform;
    [SerializeField] BoxCollider boxCollider;

    [Header("Debug: Position")]
    [SerializeField] Vector3 holderPositionLocal;

    [Header("Debug: Current Values")]
    [SerializeField] AttackCardSelectType currentSelectType;
    public AttackCardSelectType CurrentSelectType { get => currentSelectType; set => currentSelectType = value; }

    private int localMoveTweenID = -1;
    private int localScaleTweenID = -1;
    private int localRotateTweenID = -1;

    private int flipTweenID = -1;

    #region Initialization Methods
    public void Initialize(EnemyAttackCardPool pool)
    {
        enemyAttackCardPool = pool;
    }

    public void SetAttackCardData(EnemyAttackCardData attackCardData)
    {
        if (attackCardData != null)
        {
            EnemyAttackCardData = attackCardData;
        }

        aTKDot1.enabled = false;
        aTKDot2.enabled = false;
        aTKDot3.enabled = false;
        aTKDot4.enabled = false;
        aTKDot5.enabled = false;

        if (EnemyAttackCardData.HitCondi1) aTKDot1.enabled = true;
        if (EnemyAttackCardData.HitCondi2) aTKDot2.enabled = true;
        if (EnemyAttackCardData.HitCondi3) aTKDot3.enabled = true;
        if (EnemyAttackCardData.HitCondi4) aTKDot4.enabled = true;
        if (EnemyAttackCardData.HitCondi5) aTKDot5.enabled = true;

        eVADot1.enabled = false;
        eVADot2.enabled = false;
        eVADot3.enabled = false;
        eVADot4.enabled = false;
        eVADot5.enabled = false;

        if (EnemyAttackCardData.EvadeCondi1) eVADot1.enabled = true;
        if (EnemyAttackCardData.EvadeCondi2) eVADot2.enabled = true;
        if (EnemyAttackCardData.EvadeCondi3) eVADot3.enabled = true;
        if (EnemyAttackCardData.EvadeCondi4) eVADot4.enabled = true;
        if (EnemyAttackCardData.EvadeCondi5) eVADot5.enabled = true;
    }

    public void InjectEnemy(IEnemy enemy) => this.enemy = enemy;
    public void ResetEnemy() => enemy = null;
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
        Vector3 targetLocalPos = new(holderPositionLocal.x + position.x, holderPositionLocal.y + position.y, holderPositionLocal.z + position.z);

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

    public void SetCardScale(Vector3 targetScale)
    {
        if (localScaleTweenID != -1)
        {
            LeanTween.cancel(localScaleTweenID);
        }

        localScaleTweenID = LeanTween.scale(gameObject, targetScale, 0.3f)
            .setEase(LeanTweenType.easeInOutCubic)
            .setOnComplete(() =>
            {
                localScaleTweenID = -1;
            })
            .id;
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
                    ToggleCollider(true);
                })
                .id;
        }
        else
        {
            localRotateTweenID = LeanTween.rotate(gameObject, targetRotation, 0.3f)
                .setEase(LeanTweenType.easeOutCubic)
                .setOnComplete(() =>
                {
                    localRotateTweenID = -1;
                    ToggleCollider(true);
                })
                .id;
        }
    }

    public void StartAttackPlayer(IPlayer target)
    {
        currentTargetPlayer = target;

        localMoveTweenID = LeanTween.move(gameObject,
                                          currentTargetPlayer.HolderTransform.position,
                                          0.8f)
            .setOnUpdate((targetVector3) =>
            {
                Vector3 direction = currentTargetPlayer.HolderTransform.position - targetVector3;

                if (direction.sqrMagnitude > 0.001f)
                {
                    Quaternion targetDirection = Quaternion.FromToRotation(Vector3.up, direction);

                    transform.rotation = Quaternion.Slerp(transform.rotation, targetDirection, 5f * Time.deltaTime);
                }
            })
            .setEase(LeanTweenType.easeInBack)
            .setOnComplete(() =>
            {
                EnemyAttackData data = enemy.FetchAttackDataFromHandler(EnemyAttackCardData.AttackOption);


                currentTargetPlayer.TakeDamage(EnemyAttackCardData, new(data.Damage));
                enemy.MoveCardToDiscardPile(EnemyAttackCardData);
            })
            .id;
    }

    public void FlipCardUp()
    {
        if (flipTweenID != -1)
        {
            LeanTween.cancel(flipTweenID);
        }

        flipTweenID = LeanTween.rotateY(rootTransform.gameObject, 0, 0.15f)
            .setEase(LeanTweenType.easeInOutCirc)
            .setOnComplete(() =>
            {
                flipTweenID = -1;
            })
            .id;
    }

    public void FlipCardDown()
    {
        if (flipTweenID != -1)
        {
            LeanTween.cancel(flipTweenID);
        }

        flipTweenID = LeanTween.rotateY(rootTransform.gameObject, 180, 0.15f)
            .setEase(LeanTweenType.easeInOutCirc)
            .setOnComplete(() =>
            {
                flipTweenID = -1;
            })
            .id;
    }
        
    #endregion

    #region Public Methods (Utilities)
    public void ReturnCardToPool()
    {
        enemyAttackCardPool.ReturnToPool(this);
    }

    public void ToggleCollider(bool toggle)
    {
        boxCollider.enabled = toggle;
    }
    #endregion
}