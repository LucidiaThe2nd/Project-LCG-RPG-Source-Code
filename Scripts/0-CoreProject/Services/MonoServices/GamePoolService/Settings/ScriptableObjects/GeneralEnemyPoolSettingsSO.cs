using UnityEngine;

[CreateAssetMenu(fileName = "GeneralEnemyPoolSettingsSO", menuName = "LCG-RPG/Pool Settings/General Enemy Pool")]
public class GeneralEnemyPoolSettingsSO : ScriptableObject
{
    [SerializeField] GameObject subPoolPrefab;
    [SerializeField] GameObject enemyCardPrefab;

    public GameObject SubPoolPrefab => subPoolPrefab;
    public GameObject EnemyCardPrefab => enemyCardPrefab;
}
