using UnityEngine;

public class WaitForAttacksToFinish : CustomYieldInstruction
{
    private readonly ICombatService iCS;

    public override bool keepWaiting => iCS.AttackingEnemies.Count > 0 || iCS.AttackingPlayers.Count > 0;

    public WaitForAttacksToFinish(ICombatService iCS)
    {
        this.iCS = iCS;
    }
}
