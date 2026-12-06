using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAttackData", menuName = "LCG-RPG/Cards/Enemy Attack Data")]
public class EnemyAttackData : ScriptableObject
{
    [SerializeField] int damage;
    
    public int Damage => damage;
}
