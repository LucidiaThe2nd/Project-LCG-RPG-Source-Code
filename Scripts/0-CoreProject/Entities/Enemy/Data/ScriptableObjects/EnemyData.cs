using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "LCG-RPG/Enemy/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [SerializeField] GeneralEnemySettingsSO generalSettings;

    [Header("Enemy Data: Identifier")]
    [SerializeField] string enemyID; // Enemy ID is automatically named after the ScriptableObject asset name
    [SerializeField] string iDPrefix;
    [SerializeField] string iDSuffix;

    [Header("Main Enemy Data")]
    [SerializeField] string enemyName;
    [SerializeField] int startingHealth;
    [SerializeField] List<EnemyAttackCardData> enemyDeck = new();
    [SerializeField] EnemyAttackData attackA;
    [SerializeField] EnemyAttackData attackB;
    [SerializeField] EnemyAttackData attackS;
    [SerializeField] Texture2D frontFaceTexture;
    [SerializeField] Texture2D backFaceTexture;
    

    #region Properties: Identifiers
    public string EnemyID => $"{iDPrefix}{enemyID}{iDSuffix}";
    #endregion

    #region Properties: Enemy Datas
    public string EnemyName => enemyName;
    public int StartingHealth => startingHealth;
    public IReadOnlyList<EnemyAttackCardData> EnemyDeck => enemyDeck;
    public EnemyAttackData AttackA => attackA;
    public EnemyAttackData AttackB => attackB;
    public EnemyAttackData AttackS => attackS;
    public Texture2D FrontFaceTexture => frontFaceTexture;
    public Texture2D BackFaceTexture => backFaceTexture;
    #endregion

#if UNITY_EDITOR
    void OnValidate()
    {
        if (enemyID != name)
        {
            enemyID = name;
        }
    }
#endif
}
