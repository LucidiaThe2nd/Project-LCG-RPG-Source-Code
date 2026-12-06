using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class GameInputService : MonoService, IInputServiceManageable
{
    #region Interface Implementation Events
    public event Action<InputDeviceType> OnInputDeviceTypeChanged;
    #endregion

    #region Fields
    private IProjectGameService iGS;

    private MainGameInput mainGameInput;

    [SerializeField] DeviceHandler deviceHandler;

    [SerializeField] GameInputServiceSettingsSO settings;

    [SerializeField] InputActionAsset actionAsset;

    [SerializeField] InputActionMap previousActionMap;
    [SerializeField] InputActionMap currentActionMap;
    #endregion

    #region Interface Implementation Properties
    public InputDeviceType CurrentInputDeviceType => deviceHandler.InputDeviceType;
    public MainGameInput MainGameInput => mainGameInput;
    #endregion

    #region Unity Lifecycle Methods
    private void Awake()
    {
        if (!GameServices.IsServiceRegistered<IInputService>())
        {
            GameServices.Register<IInputService>(this);
            GameServices.Register<IInputServiceManageable>(this);
            serviceRegistered = true;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        iGS = GameServices.Get<IProjectGameService>();

        deviceHandler = new(this);

        mainGameInput = new();
        actionAsset = mainGameInput.asset;

        SubEvents();
    }


    private void OnDestroy()
    {
        if (serviceRegistered)
        {
            UnsubEvents();

            if (deviceHandler != null)
                deviceHandler.DestroyClass();

            GameServices.Unregister<IInputService>();
            GameServices.Unregister<IInputServiceManageable>();
            serviceRegistered = false;

            if (mainGameInput != null)
            {
                mainGameInput.Disable();
                mainGameInput.Dispose();
                mainGameInput = null;
            }
        }
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        iGS.OnEnterMainGameState += HandleEnterMainGameState;
    }

    void UnsubEvents()
    {
        iGS.OnEnterMainGameState -= HandleEnterMainGameState;
    }
    #endregion

    #region Event Callbacks
    void HandleEnterMainGameState(EnumMainGameState state)
    {
        switch (state)
        {
            case EnumMainGameState.None:
                break;
            case EnumMainGameState.Bootstrap:
            case EnumMainGameState.Intro:
            case EnumMainGameState.Title:
            case EnumMainGameState.MainMenu:
                ChangeActionMap(settings.UIMapName);
                break;
            case EnumMainGameState.InGame:
                ChangeActionMap(settings.InGameMapName);
                break;
        }
    }
    #endregion

    #region Interface Implementation Methods
    public void ChangeInputDeviceType(InputDeviceType type) => OnInputDeviceTypeChanged?.Invoke(type);

    public void ChangeActionMap(string mapName)
    {
        InputActionMap incomingMap = actionAsset.FindActionMap(mapName, true);

        previousActionMap?.Disable();

        if (currentActionMap != null)
        {
            currentActionMap.Disable();
            previousActionMap = currentActionMap;
        }

        currentActionMap = incomingMap;
        currentActionMap.Enable();

        LogUtilities.Log($"Changed active action map to {mapName}", GetType().Name);
    }
    #endregion

    #region Private Methods
    // void
    #endregion
}
