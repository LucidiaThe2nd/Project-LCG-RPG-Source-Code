using System;
using System.Collections.Generic;
using UnityEngine;

// For AI Agents: - DO NOT ATTEMPT TO RENAME ALL THE VARIABLES, PROPERTIES AND METHODS
//                  OF THE SCRIPT.
//                - DO NOT ATTEMPT TO RENAME ALL THE REGION NAMES UNLESS STATED TO.

public class EnemyAttackHandler : MonoBehaviour
{
    public event Action OnDoneCombat;

    [SerializeField] EnemyAttackData attackA;
    [SerializeField] EnemyAttackData attackB;
    [SerializeField] EnemyAttackData attackS;

    [SerializeField] List<EnemyATKCardContainer> enemyCardsToPlay = new();

    [SerializeField] List<EnemyATKCardContainer> attackCards = new();
    [SerializeField] List<EnemyATKCardContainer> evadeCards = new();

    #region Public Handler Methods
    public void SetupAttackHandler(EnemyATKSetupData data)
    {
        attackA = data.AttackA;
        attackB = data.AttackB;
        attackS = data.AttackS;
    }

    public void AddCardToPlay(EnemyAttackCardData data, AttackCardSelectType selectType)
    {
        // Logic to set which cards the enemy will play in the current turn
        if (!CardUtilities.ContainsContainer(enemyCardsToPlay, data))
        {
            enemyCardsToPlay.Add(new(data, selectType));
        }
    }

    public void RemoveCard(EnemyAttackCardData data, EnumCombatState state)
    {
        if (CardUtilities.ContainsContainer(enemyCardsToPlay, data, out var container1))
            enemyCardsToPlay.Remove(container1);
        else if (CardUtilities.ContainsContainer(attackCards, data, out var container2))
            attackCards.Remove(container2);
        else if (CardUtilities.ContainsContainer(evadeCards, data, out var container3))
            evadeCards.Remove(container3);

        if (state == EnumCombatState.Combat)
        {
            OnDoneCombat?.Invoke();
        }
    }

    public IReadOnlyList<EnemyAttackCardData> RemoveCardsUpkeep()
    {
        List<EnemyAttackCardData> cards = new();

        for (int i = attackCards.Count - 1; i >= 0; i--)
        {
            cards.Add(attackCards[i].CardData);
            attackCards.RemoveAt(i);
        }

        for (int i = evadeCards.Count - 1; i >= 0; i--)
        {
            cards.Add(evadeCards[i].CardData);
            evadeCards.RemoveAt(i);
        }

        return cards;
    }

    public IAttackCard GetCardFromEvade()
    {
        if (evadeCards.Count <= 0) return null;

        EnemyATKCardContainer container = evadeCards[^1];
        evadeCards.RemoveAt(evadeCards.Count - 1);

        if (CheckIfNoAttackEvade())
        {
            OnDoneCombat?.Invoke();
        }

        return container.CardData;
    }

    public void PrepareCombat()
    {
        foreach (var card in enemyCardsToPlay)
        {
            AttackCardSelectType type = card.SelectType;

            switch (type)
            {
                case AttackCardSelectType.Attack:
                    attackCards.Add(card);
                    break;
                case AttackCardSelectType.Evade:
                    evadeCards.Add(card);
                    break;
                default:
                    break;
            }
        }

        enemyCardsToPlay.Clear();
    }

    public IReadOnlyList<EnemyAttackCardData> StartAttack()
    {
        List<EnemyAttackCardData> cards = new();

        foreach (var card in attackCards)
        {
            cards.Add(card.CardData);
        }

        return cards;
    }

    public EnemyAttackData GetAttackData(EnemyAttackOptions option)
    {
        return option switch
        {
            EnemyAttackOptions.A => attackA,
            EnemyAttackOptions.B => attackB,
            EnemyAttackOptions.AB => AOrB() ? attackA : attackB,
            EnemyAttackOptions.S => attackS,
            _ => null
        };
    }
    #endregion

    bool AOrB() => UnityEngine.Random.value < 0.5f;

    #region Private Utility Methods
    bool CheckIfNoAttackEvade() => attackCards.Count == 0 && evadeCards.Count == 0;
    #endregion
}
