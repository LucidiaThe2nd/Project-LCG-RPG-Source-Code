using UnityEngine;

public class WaitUntilLoadingPageDone : CustomYieldInstruction
{
    private bool hasLoggedWaitingMessage;

    public UIAnimType TypeToCompare { get; private set; }
    public UIAnimType CurrentType { get; set; }

    public override bool keepWaiting
    {
        get
        {
            bool shouldKeepWaiting = TypeToCompare != CurrentType;
            if (shouldKeepWaiting && !hasLoggedWaitingMessage)
            {
                LogUtilities.Log($"Waiting until Current Type is: {TypeToCompare}. (Currently {CurrentType}) ", GetType().Name);
                hasLoggedWaitingMessage = true;
            }

            return shouldKeepWaiting;
        }
    }

    public void PrepareConditions(UIAnimType uIAnimType)
    {
        TypeToCompare = uIAnimType;
        CurrentType = UIAnimType.None;
        hasLoggedWaitingMessage = false;
    }

    public override void Reset()
    {
        // do nothing
    }
}