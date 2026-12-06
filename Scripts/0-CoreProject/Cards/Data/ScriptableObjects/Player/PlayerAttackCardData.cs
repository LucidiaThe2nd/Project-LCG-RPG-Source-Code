using UnityEngine;

using CardUtil = CardUtilities;

[CreateAssetMenu(fileName = "PlayerAttackCardData", menuName = "LCG-RPG/Cards/Player Attack Card Data")]
public class PlayerAttackCardData : BaseCardData, IAttackCard
{    
    [Header("Attack Card Data")]
    [SerializeField] int damage;

    #region Interface Implementation Methods
    public int Damage => damage;
    #endregion

#if UNITY_EDITOR
    #region Context Menu Methods
    [ContextMenu("DEBUG/Generate Card Data")]
    public void GenerateData()
    {
        CardUtil.RandomBool(ref hitCondi1);
        CardUtil.RandomBool(ref hitCondi2);
        CardUtil.RandomBool(ref hitCondi3);
        CardUtil.RandomBool(ref hitCondi4);
        CardUtil.RandomBool(ref hitCondi5);

        CardUtil.RandomBool(ref evadeCondi1);
        CardUtil.RandomBool(ref evadeCondi2);
        CardUtil.RandomBool(ref evadeCondi3);
        CardUtil.RandomBool(ref evadeCondi4);
        CardUtil.RandomBool(ref evadeCondi5);
    }
    #endregion

    #region Editor only Methods
    private void OnValidate()
    {
        if (cardID != name)
        {
            cardID = name;

            UnityEditor.EditorUtility.SetDirty(this);
        }
    }
    #endregion
#endif
}

public enum DamageType
{
    Physical, Poison, Bleed, Burn
}