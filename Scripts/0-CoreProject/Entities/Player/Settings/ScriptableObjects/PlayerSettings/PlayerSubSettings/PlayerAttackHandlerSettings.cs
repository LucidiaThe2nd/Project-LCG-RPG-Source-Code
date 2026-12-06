using UnityEngine;

// Class Name: Player Attack Handler Settings
// Description: Stores the initial hand-size setting for the player's attack handler.
// Responsibilities:
// - Provides the initial maximum hand size.
// Interfaces: None

[System.Serializable]
public class PlayerAttackHandlerSettings
{
    [SerializeField] int initialMaxHandSize = 5;

    public int InitialMaxHandSize => initialMaxHandSize;
}
