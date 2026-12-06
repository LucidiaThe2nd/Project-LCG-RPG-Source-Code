using UnityEngine;
using Unity.Cinemachine;

// Class Name: Enemy Renderer Handler
// Description: Applies enemy rendering data and keeps the card renderer facing the active camera.
// Responsibilities:
// - Initializes enemy face textures from enemy data.
// - Reorients the card renderer whenever Cinemachine updates the camera.
// Interfaces: None

public class EnemyRendererHandler : MonoBehaviour
{
    #region Fields
    private ICameraService iCS;
    private Camera mainCamera;

    [Header("Components")]
    [SerializeField] Transform cardRendererRoot;

    [Header("Renderers")]
    [SerializeField] MeshRenderer frontFaceRenderer;
    [SerializeField] MeshRenderer backFaceRenderer;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        iCS = GameServices.Get<ICameraService>();
        mainCamera = iCS.CurrentMainCamera;
    }

    private void OnEnable()
    {
        SubEvents();
    }

    private void OnDisable()
    {
        UnsubEvents();
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.AddListener(HandleCameraUpdated);
        iCS.OnMainCameraChanged += HandleMainCameraChanged;
    }

    void UnsubEvents()
    {
        CinemachineCore.CameraUpdatedEvent.RemoveListener(HandleCameraUpdated);
        iCS.OnMainCameraChanged -= HandleMainCameraChanged;
    }
    #endregion

    #region Event Callbacks
    void HandleCameraUpdated(CinemachineBrain brain)
    {
        if (cardRendererRoot != null && mainCamera != null)
        {
            cardRendererRoot.LookAt(mainCamera.transform.position);
        }
    }

    void HandleMainCameraChanged(Camera incomingCamera)
    {
        mainCamera = incomingCamera;

        if (cardRendererRoot != null && incomingCamera != null)
        {
            cardRendererRoot.LookAt(incomingCamera.transform.position);
        }
    }
    #endregion

    // ================================================================================== //

    #region Material Setup Methods
    public void SetupTexture(EnemyData enemyData)
    {
        if (enemyData == null) return;

        MaterialPropertyBlock propertyBlock = new();

        // Setup front face
        if (frontFaceRenderer != null)
        {
            frontFaceRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetTexture("_BaseMap", enemyData.FrontFaceTexture);
            frontFaceRenderer.SetPropertyBlock(propertyBlock);
        }

        // Setup back face
        if (backFaceRenderer != null)
        {
            backFaceRenderer.GetPropertyBlock(propertyBlock);
            propertyBlock.SetTexture("_BaseMap", enemyData.BackFaceTexture);
            backFaceRenderer.SetPropertyBlock(propertyBlock);
        }
    }
    #endregion
}