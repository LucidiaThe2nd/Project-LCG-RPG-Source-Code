using UnityEngine;

// Class Name: Player Stats Settings
// Description: Stores the player's starting health value.
// Responsibilities:
// - Provides the initial health value used by PlayerStats.
// Interfaces: None

[System.Serializable]
public class PlayerStatsSettings
{
    [SerializeField] int startingHealth = 10;

    public int StartingHealth => startingHealth;
}
