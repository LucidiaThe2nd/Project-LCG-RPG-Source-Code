using System;
using UnityEngine;

public interface IUIService : IBaseService
{
    UIServiceSettingsSO UIServiceSettingsSO { get; }

    Canvas LoadingUICanvas { get; }
    Canvas PersistentCanvas { get; }
}

public interface IUIServiceManageable : IUIService
{
    event Action<AnimationDoneData> OnDonePlaying;

    void OpenPage(UIPageSO page);
    void CloseTopPage();
    void OpenLoadingPage(UIPageSO loadingPage);
    void CloseLoadingPage();
    void RegisterPage(UIPage page);
    void UnregisterPage(UIPage page);
    void PrepareLoadingPage(UIPageSO loadingPage);
    void SendDonePlayingEvent(AnimationDoneData animationDoneData);

    void PingAnimationDone();

}