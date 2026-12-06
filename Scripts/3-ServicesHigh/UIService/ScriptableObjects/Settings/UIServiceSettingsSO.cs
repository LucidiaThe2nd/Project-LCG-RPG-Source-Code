using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "UIServiceSettings", menuName = "LCG-RPG/Service Settings/UI Service Settings")]
public class UIServiceSettingsSO : ScriptableObject
{
    [SerializeField] DebugHelperSO debugHelperSO;

    [SerializeField] bool debugMode;
    [SerializeField] bool dontSendLoadingPageDoneEvent;

    [Header("Loading Page Prefabs")]
    [SerializeField] List<GameObject> loadingPagePrefabs;

    [Header("In Game Persistent Pages")]
    [SerializeField] List<GameObject> inGamePersistentPagePrefabs;

    public bool DebugMode => debugMode && debugHelperSO.DebugMode;
    public bool DontSendLoadingPageDoneEvent => debugMode && dontSendLoadingPageDoneEvent;

    public IReadOnlyList<GameObject> LoadingPagePrefabs => loadingPagePrefabs;
    public IReadOnlyList<GameObject> InGamePersistentPagePrefabs => inGamePersistentPagePrefabs;
}