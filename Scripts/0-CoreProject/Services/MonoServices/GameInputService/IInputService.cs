using System;
using UnityEngine;

public interface IInputService : IBaseService
{
    event Action<InputDeviceType> OnInputDeviceTypeChanged;

    InputDeviceType CurrentInputDeviceType { get; }

    MainGameInput MainGameInput { get; }
}

public interface IInputServiceManageable : IInputService
{
    void ChangeActionMap(string mapName);

    void ChangeInputDeviceType(InputDeviceType type);
}
