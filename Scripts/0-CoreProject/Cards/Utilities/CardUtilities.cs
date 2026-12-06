using System.Collections.Generic;
using UnityEngine;

public static class CardUtilities
{
    public static bool ContainsContainer<T>(IReadOnlyList<T> list, BaseCardData data) where T : ICardContainer
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i].CardData == data)
            {
                return true;
            }
        }

        return false;
    }

    public static bool ContainsContainer<T>(IReadOnlyList<T> list, BaseCardData data, out T container) where T : class, ICardContainer
    {
        for (int i = list.Count - 1; i >= 0; i--)
        {
            if (list[i].CardData == data)
            {
                container = list[i];
                return true;
            }
        }

        container = null;
        return false;
    }

    public static void RandomBool(ref bool booleanToChange)
    {
        booleanToChange = Random.value < 0.5f;
    }

    public static bool GetAttackDotCount(IAttackCard card, out int count)
    {
        count = 0;

        if (card.HitCondi1) count++;
        if (card.HitCondi2) count++;
        if (card.HitCondi3) count++;
        if (card.HitCondi4) count++;
        if (card.HitCondi5) count++;

        return count > 0;
    }

    public static bool GetEvadeDotCount(IAttackCard card, out int count)
    {
        count = 0;

        if (card.EvadeCondi1) count++;
        if (card.EvadeCondi2) count++;
        if (card.EvadeCondi3) count++;
        if (card.EvadeCondi4) count++;
        if (card.EvadeCondi5) count++;

        return count > 0;
    }

    public static int CompareCardDots(IAttackCard a, IAttackCard e)
    {
        return (a.HitCondi1 && e.EvadeCondi5 ? 1 : 0) + 
               (a.HitCondi2 && e.EvadeCondi4 ? 1 : 0) +
               (a.HitCondi3 && e.EvadeCondi3 ? 1 : 0) +
               (a.HitCondi4 && e.EvadeCondi2 ? 1 : 0) +
               (a.HitCondi5 && e.EvadeCondi1 ? 1 : 0);
    }
}