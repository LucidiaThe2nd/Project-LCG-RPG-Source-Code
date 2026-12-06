using UnityEngine;

[CreateAssetMenu(fileName = "DebugHelperSO", menuName = "LCG-RPG/Debug/Debug Helper ScriptableObject")]
public class DebugHelperSO : ScriptableObject
{
    [Header("Toggle Debug")]
    public bool DebugMode = false;
}
