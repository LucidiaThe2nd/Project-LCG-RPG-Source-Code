using UnityEngine;

[CreateAssetMenu(fileName = "WorldData", menuName = "LCG-RPG/Scenes/World Data")]
public class WorldData : SceneData
{
    public override EnumMainGameState DefaultMainGameState => EnumMainGameState.InGame;

    [SerializeField] GameObject[] rootEnvironmentPrefabs;
    [SerializeField] GameObject battleEnvironmentPrefab;

    public GameObject[] RootEnvironmentPrefabs => rootEnvironmentPrefabs;
    public GameObject BattleEnvironmentPrefab => battleEnvironmentPrefab;
}