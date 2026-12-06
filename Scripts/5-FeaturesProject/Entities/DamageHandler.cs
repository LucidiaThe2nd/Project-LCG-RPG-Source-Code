using System;
using UnityEngine;

public class DamageHandler : MonoBehaviour
{
    public Func<IAttackCard> GetAttackCard;

    public event Action<AttackHitType, int> OnSendDamage;

    public void HandleDamage(IAttackCard attackerCard, DamageData data)
    {
        IAttackCard evadeCard = GetAttackCard?.Invoke();

        AttackHitType hitType = AttackHitType.Miss;
        int currentDamage = 0;

        if (evadeCard == null)
        {
            hitType = AttackHitType.Hit;
            currentDamage = data.Damage;
            OnSendDamage?.Invoke(hitType, currentDamage);
            return;
        }

        CardUtilities.GetEvadeDotCount(evadeCard, out int neededCount);

        // Edge-case fix (currently disabled):
        // Current implementation might be intentional and this edge case might be discarded
        // bool hasEvadeDots = CardUtilities.GetEvadeDotCount(evadeCard, out int neededCount);
        // if (!hasEvadeDots)
        // {
        //     hitType = AttackHitType.Hit;
        //     currentDamage = data.Damage;
        //     OnSendDamage?.Invoke(hitType, currentDamage);
        //     return;
        // }

        int hitDots = CardUtilities.CompareCardDots(attackerCard, evadeCard);

        if (hitDots >= neededCount)
        {
            hitType = AttackHitType.Critical;
            currentDamage = data.Damage * 2;
            OnSendDamage?.Invoke(hitType, currentDamage);
            return;
        }
        else if (hitDots < neededCount && hitDots > 0)
        {
            hitType = AttackHitType.Hit;
            currentDamage = data.Damage;
            OnSendDamage?.Invoke(hitType, currentDamage);
            return;
        }
        
        OnSendDamage?.Invoke(hitType, currentDamage);
    }
}
