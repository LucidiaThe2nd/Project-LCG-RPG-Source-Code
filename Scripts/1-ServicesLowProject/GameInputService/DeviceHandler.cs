using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.DualShock;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.XInput;

// Class Name: Device Handler
// Description: Tracks the active input device by receiving raw Input System events.
// Responsibilities:
// - Subscribes to and unsubscribes from raw input events.
// - Identifies supported input devices and reports changes to the input service.
// Interfaces: None

[Serializable]
public class DeviceHandler
{
    #region Fields
    private InputDevice currentDevice;

    private readonly IInputServiceManageable iISM;

    [Header("Device")]
    [SerializeField] InputDeviceType inputDeviceType;
    #endregion

    #region Class Only Properties
    public InputDeviceType InputDeviceType => inputDeviceType;
    #endregion

    #region Constructor
    public DeviceHandler(IInputServiceManageable iISM)
    {
        this.iISM = iISM;

        SubEvents();
    }
    #endregion

    #region Public Methods
    public void DestroyClass()
    {
        UnsubEvents();
    }
    #endregion

    #region Event Subscriptions
    void SubEvents()
    {
        InputSystem.onEvent += HandleInput;
    }

    void UnsubEvents()
    {
        InputSystem.onEvent -= HandleInput;
    }
    #endregion

    #region Event Callbacks
    void HandleInput(InputEventPtr eventPtr, InputDevice device)
    {
        if (!eventPtr.IsA<StateEvent>() && !eventPtr.IsA<DeltaStateEvent>())
            return;

        if (currentDevice == device)
            return;

        InputDeviceType newInputType = GetInputDevice(device);
        if (newInputType == InputDeviceType.Unknown) return;

        foreach (var control in eventPtr.EnumerateChangedControls(device, 0.1f))
        {            
            currentDevice = device;
            if (inputDeviceType != newInputType)
            {
                inputDeviceType = newInputType;
                iISM.ChangeInputDeviceType(newInputType);
            }
            break;
        }
    }
    #endregion

    #region Utility Methods
    InputDeviceType GetInputDevice(InputDevice device)
    {
        return device switch
        {
            Keyboard => InputDeviceType.Keyboard,
            Mouse => InputDeviceType.KeyboardMouse,
            XInputController => InputDeviceType.Xbox,
            DualShock4GamepadHID => InputDeviceType.DualShock4,
            DualSenseGamepadHID => InputDeviceType.DualSense,
            _ => InputDeviceType.Unknown,
        };
    }
    #endregion
}