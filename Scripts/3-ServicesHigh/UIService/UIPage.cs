using System;
using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public class UIPage : MonoBehaviour
{
    private ISceneServiceManageable iSSM;
    private IUIServiceManageable iUISM;

    private readonly List<IUIServiceSelectable> selectables = new();

    public event Action OnRefreshPage;

    [Header("Service Level Settings")]
    [SerializeField] UIServiceSettingsSO uIServiceSettingsSO;

    [Header("UI Page References")]
    [Tooltip("The information of the UI Page")]
    [SerializeField] UIPageSO uIPageSO;

    [Tooltip("The GameObject holding the contents of the UI Page")]
    [SerializeField] GameObject contentObj;

    [SerializeField] UIAnimHandler uIAnimHandler; // Add HideInInspector when deemed functional

    [Header("Page Settings")]
    [SerializeField] bool useAnimator;

    [Header("Editor Only Settings")]
    [SerializeField] bool autoSetRootContentName;

    private bool isOpen;

    #region Class Properties
    public UIPageSO UIPageSO => uIPageSO;
    public UIPageType UIPageType => uIPageSO.UIPageType;
    public OpenPageType OpenPageType => uIPageSO.OpenPageType;
    public string PageID => uIPageSO != null ? uIPageSO.PageID : "";
    public bool IsOpen => isOpen;

    public bool PageRegistered { get; set; }
    #endregion

    #region Editor Only Properties
    public bool AutoSetRootContentName => autoSetRootContentName;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        iSSM = GameServices.Get<ISceneServiceManageable>();
        iUISM = GameServices.Get<IUIServiceManageable>();
        uIServiceSettingsSO = iUISM.UIServiceSettingsSO;

        iUISM.RegisterPage(this);
    }

    private void OnDestroy()
    {
        iUISM.UnregisterPage(this);
    }
    #endregion

    #region Public Methods
    /// <summary>
    /// Marks the page open and activates its content, playing the configured open animation when enabled.
    /// </summary>
    public void DisplayPage()
    {
        isOpen = true;

        contentObj.SetActive(true);

        if (uIAnimHandler != null &&
            uIAnimHandler.HasAnAnimator &&
            useAnimator)
        {
            uIAnimHandler.PlayOpenAnimation();
        }
    }

    /// <summary>
    /// Marks the page closed and plays the configured close animation when enabled; otherwise deactivates its content.
    /// </summary>
    public void HidePage()
    {
        isOpen = false;

        if (uIAnimHandler != null &&
            uIAnimHandler.HasAnAnimator &&
            useAnimator)
        {
            uIAnimHandler.PlayCloseAnimation();
            return;
        }

        contentObj.SetActive(false);
    }

    /// <summary>
    /// Immediately deactivates the page content and marks it closed without playing an animation.
    /// </summary>
    public void DisableContentPage()
    {
        isOpen = false;

        contentObj.SetActive(false);
    }

    /// <summary>
    /// Immediately activates the page content and marks it open without playing an animation.
    /// </summary>
    public void EnableContentPage()
    {
        isOpen = true;

        contentObj.SetActive(true);
    }

    public void UIAnimatorFinished(UIAnimType doneType)
    {
        if (UIPageType == UIPageType.Loading && !uIServiceSettingsSO.DontSendLoadingPageDoneEvent)
        {
            iSSM.LoadingPageDone(doneType);
        }

        if (doneType == UIAnimType.Close)
        {
            DisableContentPage();
            iUISM.PingAnimationDone();
        }
    }

    public void SetInteractable(bool value)
    {
        foreach (IUIServiceSelectable selectable in selectables)
        {
            if (selectable != null)
                selectable.Interactable = value;
        }   

        if (value)
            OnRefreshPage?.Invoke();
    }

    public void RegisterSelectable(IUIServiceSelectable serviceSelectable)
    {
        if (!selectables.Contains(serviceSelectable))
            selectables.Add(serviceSelectable);
    }

    public void UnregisterSelectable(IUIServiceSelectable serviceSelectable)
    {
        if (selectables.Contains(serviceSelectable))
            selectables.Remove(serviceSelectable);
    }
    #endregion

#if UNITY_EDITOR
    public void AutoSetReferenceSettings()
    {
        // Get the UIContent
        if (contentObj == null)
        {
            Transform[] transforms = GetComponentsInChildren<Transform>();

            foreach (var trans in transforms)
            {
                if (trans == transform) continue;

                if (trans.CompareTag("UIContent"))
                {
                    contentObj = trans.gameObject;
                    break;
                }
            }
        }

        if (uIAnimHandler == null &&
            useAnimator &&
            !Application.isPlaying)
        {
            UIAnimHandler handler = GetComponent<UIAnimHandler>();

            if (handler != null)
                uIAnimHandler = handler;
            else
                uIAnimHandler = gameObject.AddComponent<UIAnimHandler>();
        }

        if (autoSetRootContentName)
            SetRootContentName();
    }

    public void SetRootContentName()
    {
        if (uIPageSO != null && name != PageID + "Root")
        {
            name = PageID + "Root";
        }

        if (contentObj != null && contentObj.name != PageID + "Contents")
            contentObj.name = PageID + "Contents";
    }
#endif
} 
