using UnityEngine;

public class WaitForLoadingPageFlag : CustomYieldInstruction
{
    public bool LoadingPageDone { get; set; }

    public override bool keepWaiting => !LoadingPageDone;

    public void PrepareYieldInstruction()
    {
        LoadingPageDone = false;
    }
}