using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAttackCardData", menuName = "LCG-RPG/Cards/Enemy Attack Card Data")]
public class EnemyAttackCardData : BaseCardData, IAttackCard
{
    [SerializeField] EnemyAttackOptions attackOption;

    public EnemyAttackOptions AttackOption => attackOption;

    public int Damage => throw new System.NotImplementedException();

#if UNITY_EDITOR
    #region Editor only Methods
    private void OnValidate()
    {
        if (cardID != name)
        {
            cardID = name;

            UnityEditor.EditorUtility.SetDirty(this);
        }
    }

    [ContextMenu("DEBUG/Generate Card Data")]
    public void GenerateData()
    {
        CardUtilities.RandomBool(ref hitCondi1);
        CardUtilities.RandomBool(ref hitCondi2);
        CardUtilities.RandomBool(ref hitCondi3);
        CardUtilities.RandomBool(ref hitCondi4);
        CardUtilities.RandomBool(ref hitCondi5);

        CardUtilities.RandomBool(ref evadeCondi1);
        CardUtilities.RandomBool(ref evadeCondi2);
        CardUtilities.RandomBool(ref evadeCondi3);
        CardUtilities.RandomBool(ref evadeCondi4);
        CardUtilities.RandomBool(ref evadeCondi5);
    }

    [ContextMenu("DEBUG/Randomize Attack Option")]
    public void RandomizeATKOption()
    {
        System.Array array = System.Enum.GetValues(typeof(EnemyAttackOptions));

        attackOption = (EnemyAttackOptions)array.GetValue(Random.Range(0, array.Length));
    }
    #endregion
#endif
}

public enum EnemyAttackOptions
{
    A, B, AB, S
}