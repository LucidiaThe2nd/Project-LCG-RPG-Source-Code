using UnityEngine;

[CreateAssetMenu(fileName = "InitialPlayerData", menuName = "LCG-RPG/Initial Values/Initial Player Data")]
public class InitialPlayerData : ScriptableObject
{
    public int Health;
    public int StartingDeckSize;
}
