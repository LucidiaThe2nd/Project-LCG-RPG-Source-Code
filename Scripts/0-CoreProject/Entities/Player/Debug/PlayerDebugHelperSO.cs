using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "PlayerDebugHelperSO", menuName = "LCG-RPG/Debug/Player Debug Helper ScriptableObject")]
public class PlayerDebugHelperSO : ScriptableObject
{
    [SerializeField] DebugHelperSO debugHelperSO;

    // Attack Deck
    [SerializeField] bool overrideAttackDeck = false;
    [SerializeField] List<PlayerAttackCardData> attackDeckOverride = new();

    // Card Removal
    [SerializeField] bool allowMoveCardOptions;

#if UNITY_EDITOR
    public PlayerAttackCardData AddToAttackDeckOverride;
#endif

    // Properties: Debug
    public bool IsDebugActive => debugHelperSO != null && debugHelperSO.DebugMode;

    // Properties: Attack Deck    
    public bool OverrideAttackDeck => overrideAttackDeck;
    public List<PlayerAttackCardData> AttackDeckOverride => attackDeckOverride;

    // Properties: Card Removal
    public bool AllowMoveCardOptions => allowMoveCardOptions;

#if UNITY_EDITOR
    private void OnValidate()
    {    
        for (int i = attackDeckOverride.Count - 1; i >= 0; i--)
        {
            if (attackDeckOverride[i] == null)
            {
                attackDeckOverride.RemoveAt(i);
            }
        }

        if (AddToAttackDeckOverride != null)
        {
            attackDeckOverride.Add(AddToAttackDeckOverride);
            AddToAttackDeckOverride = null;
        }
    }
#endif
}
