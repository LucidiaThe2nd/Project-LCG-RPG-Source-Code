using UnityEngine;
using UnityEngine.SceneManagement;

[CreateAssetMenu(fileName = "SceneData", menuName = "LCG-RPG/Scenes/Scene Data")]
public class SceneData : ScriptableObject
{
    [Tooltip("The actual scene name of the scene.")]
    [SerializeField] protected string sceneName;
    [SerializeField] protected UIPageSO sceneDefaultPage;
    [SerializeField] EnumMainGameState defaultMainGameState;

    public string SceneName => sceneName;
    public UIPageSO SceneDefaultPage => sceneDefaultPage;
    public virtual EnumMainGameState DefaultMainGameState => defaultMainGameState;
    public bool IsSceneLoaded => SceneManager.GetSceneByName(sceneName).isLoaded;
}