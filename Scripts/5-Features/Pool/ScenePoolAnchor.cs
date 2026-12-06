using UnityEngine;

public class ScenePoolAnchor : MonoBehaviour
{
    private IPoolService iPoS;

    private void OnDestroy()
    {
        iPoS.AnchorDestroyed();
    }

    public void Initialize(IPoolService service)
    {
        iPoS = service;
    }
}
