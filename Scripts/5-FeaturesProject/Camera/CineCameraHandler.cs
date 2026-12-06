using System;
using Unity.Cinemachine;
using UnityEngine;

[RequireComponent(typeof(CinemachineCamera))]
public class CineCameraHandler : MonoBehaviour, IGameCamera
{
    #region Fields
    private IEntityService iES;
    private ICameraServiceManageable iCaSM;

    private IPlayer player;

    [Header("Dependencies")]
    [SerializeField] CinemachineCamera cinemachineCamera;

    [Header("Procedural Components")]
    [SerializeField] CinemachineFollow cinemachineFollow;

    [Header("Settings: Values")]
    [SerializeField] CameraIDSO handlerIDSO;
    #endregion

    #region Class Only Properties
    public CinemachineCamera CinemachineCamera => cinemachineCamera;
    #endregion

    #region Interface Implementation Properties
    public CameraID CameraID { get; private set; }
    #endregion

    #region Unity Methods
    private void Awake()
    {
        iES = GameServices.Get<IEntityService>();
        iCaSM = GameServices.Get<ICameraServiceManageable>();

        CameraID = new(GetInstanceID(), handlerIDSO);

        iCaSM.RegisterGameCamera(this);

        SubEvents();
    }

    private void OnEnable()
    {
        HandlePlayerChanged(iES.IPlayer);
    }

    private void OnDestroy()
    {
        UnsubEvents();

        iCaSM.UnregisterGameCamera(this);
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        iES.OnPlayerChanged += HandlePlayerChanged;
    }

    void UnsubEvents()
    {       
        iES.OnPlayerChanged -= HandlePlayerChanged;
    }

    #endregion

    #region Event Callbacks
    void HandlePlayerChanged(IPlayer pPlayer)
    {
        player = pPlayer;
        
        if (player != null)
            cinemachineCamera.Target.TrackingTarget = player.LookAtTransform;
    }
#endregion

#if UNITY_EDITOR
    #region Unity Editor Methods
    public void AutoSetReferenceSettings()
    {
        if (cinemachineCamera == null)
        {
            var getCamera = GetComponent<CinemachineCamera>();
            cinemachineCamera = getCamera;
        }
    }
    #endregion
#endif
}