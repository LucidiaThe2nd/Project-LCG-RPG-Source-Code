using UnityEngine;

[CreateAssetMenu(fileName = "CombatServiceSettings", menuName = "LCG-RPG/Service Settings/Combat Service Settings")]
public class CombatServiceSettingsSO : ScriptableObject
{
    [SerializeField] UIPageSO enterCombatLoadingPage;
    [SerializeField] UIPageSO exitCombatLoadingPage;
    [SerializeField] SceneData combatScene;

    [SerializeField] string startPhaseText;
    [SerializeField] string actionPhaseText;
    [SerializeField] string combatPhaseText;

    public UIPageSO EnterCombatLoadingPage => enterCombatLoadingPage;
    public UIPageSO ExitCombatLoadingPage => exitCombatLoadingPage;
    public SceneData CombatScene => combatScene;

    public string StartPhaseText => startPhaseText;
    public string ActionPhaseText => actionPhaseText;
    public string CombatPhaseText => combatPhaseText;
}