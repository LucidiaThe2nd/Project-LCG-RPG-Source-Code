using System;
using System.Collections.Generic;
using UnityEngine;

public interface IEntity
{
    // Base entity interface for all entities for future expansion

    // Unity related interfaces
    Transform transform { get; }
    GameObject gameObject { get; }

    Transform LookAtTransform { get; }

    void Initialize();
}

public interface IPlayer : IEntity, IDamageable, IHealable
{
    // Events
    event Action<AttackCardMoveType> OnAttackCardMoved;
    
    // Properties
    Transform HolderTransform { get; }
    IReadOnlyStats Stats { get; }
    IReadOnlyList<PlayerAttackCardData> CurrentDeck { get; }
    CardsHolder CardsHolder { get; }
    IInteractable CurrentInteractable { get; }

    // Deck related methods

    // void AddToDeck(PlayerAttackCardData card;
    void SendCardToPlay(AttackCardHandler handler, AttackCardSelectType selectType);
    void SendCardToPlay(AttackCardHandler handler, AttackCardSelectType selectType, Action otherActions);
    void SendPlayedCardToHand(AttackCardHandler handler);
    void SendPlayedCardToHand(AttackCardHandler handler, Action otherActions);
    void MoveCard(PlayerAttackCardData data, CardMoveMethod cardMoveMethod);
    void RemoveCard(PlayerAttackCardData data);
    void InjectCardsHolder(CardsHolder holder);
}

public interface IEnemy : IEntity, IDamageable, IHealable
{
    IReadOnlyStats Stats { get; }

    int EntityInstanceID { get; }
    string EntityID { get; }


    // Methods
    void SetupEnemy(EnemyData data, object pool);
    void SetupSpawner(EnemySpawner spawner);
    void MoveCardToDiscardPile(EnemyAttackCardData data);
    EnemyAttackData FetchAttackDataFromHandler(EnemyAttackOptions option);
    Vector3 GetColliderTopRightCorner(bool getLocal = false);
}