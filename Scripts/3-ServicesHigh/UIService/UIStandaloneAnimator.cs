using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: UI Standalone Animator
// Description: Plays UI animation groups independently of pages and page animation handlers.
// Responsibilities:
// - Initializes configured animation groups for a standalone UI element.
// - Auto-references the nearest standalone animator group and registers with it at runtime.
// - Plays, stops, and reports completion for open and close animations.
// Interfaces: IUIAnimator

[RequireComponent(typeof(RectTransform))]
public class UIStandaloneAnimator : MonoBehaviour, IUIAnimator
{
    #region Fields
    private IUIServiceManageable iUISM;

    [Header("Components")]
    [SerializeField] UIStandaloneAnimatorGroup standaloneAnimatorGroup;
    [SerializeField] RectTransform rectTransform;
    [SerializeField] CanvasGroup canvasGroup;

    [Header("Animations")]
    [SerializeField] List<UIAnimationGroup> animationGroups = new();

    [Header("Instantiated Data")]
    [SerializeField] List<UIAnimationGroup> instantiatedAnimGroups = new();

    [Header("Debug Values")]
    [SerializeField] int doneAnimating;
    [SerializeField] bool isAnimating;

    [Header("Debug Values: Tween IDs")]
    [SerializeField] int moveTweenID = -1;
    [SerializeField] int scaleTweenID = -1;
    [SerializeField] int rotateTweenID = -1;
    [SerializeField] int fadeTweenID = -1;

    private bool isRefreshing = false;
    #endregion

    #region Interface Implementation Events
    public event Action<IUIAnimator> OnAnimatorDone;
    #endregion

    #region Interface Implementation Properties
    public int MoveTweenID { get => moveTweenID; set => moveTweenID = value; }
    public int ScaleTweenID { get => scaleTweenID; set => scaleTweenID = value; }
    public int RotateTweenID { get => rotateTweenID; set => rotateTweenID = value; }
    public int FadeTweenID { get => fadeTweenID; set => fadeTweenID = value; }

    public virtual bool IsLooper => false;
    public string AnimatorGroupID => standaloneAnimatorGroup != null ? standaloneAnimatorGroup.name : name;
    public string AnimatorID => name;
    #endregion

    #region Unity Methods
    private void Awake()
    {
        iUISM = GameServices.Get<IUIServiceManageable>();

        if (standaloneAnimatorGroup != null)
            standaloneAnimatorGroup.RegisterAnimator(this);

        InstantiateAnimationGroups();
    }

    private void Start()
    {
        ImmediateClose();
    }

    private void OnDestroy()
    {
        if (standaloneAnimatorGroup != null)
            standaloneAnimatorGroup.UnregisterAnimator(this);
    }
    #endregion

    #region Event Callbacks
    void HandleAnimationGroupDone(UIAnimationGroup animationGroup)
    {
        animationGroup.OnAnimationGroupDone -= HandleAnimationGroupDone;
        doneAnimating++;

        if (doneAnimating == instantiatedAnimGroups.Count)
        {
            OnAnimatorDone?.Invoke(this);
            isAnimating = false;
        }
    }
    #endregion

    #region Interface Implementation Methods
    public virtual void OpenAnimation()
    {
        if (instantiatedAnimGroups.Count == 0)
        {
            OnAnimatorDone?.Invoke(this);
            isAnimating = false;
            return;
        }

        ResetDoneCount();
        isAnimating = true;

        foreach (UIAnimationGroup animationGroup in instantiatedAnimGroups)
        {
            animationGroup.OnAnimationGroupDone += HandleAnimationGroupDone;
            animationGroup.OpenAnimation();
        }
    }

    public virtual void CloseAnimation()
    {
        if (instantiatedAnimGroups.Count == 0)
        {
            OnAnimatorDone?.Invoke(this);
            isAnimating = false;
            return;
        }

        ResetDoneCount();
        isAnimating = true;

        foreach (UIAnimationGroup animationGroup in instantiatedAnimGroups)
        {
            animationGroup.OnAnimationGroupDone += HandleAnimationGroupDone;
            animationGroup.CloseAnimation();
        }
    }

    public virtual void StopAnimation()
    {
        if (instantiatedAnimGroups.Count == 0) return;

        ResetDoneCount();

        if (!isRefreshing)
        {
            isAnimating = false;
        }

        foreach (UIAnimationGroup animationGroup in instantiatedAnimGroups)
        {
            animationGroup.OnAnimationGroupDone -= HandleAnimationGroupDone;
            animationGroup.StopAnimation();
        }
    }
    #endregion

    #region Public Methods
    public void ReinstantiateAnimationGroups()
    {
        isRefreshing = true;

        if (isAnimating)
        {
            StopAnimation();
        }

        LogUtilities.Log("Refreshing Animation", GetType().Name, gameObject);

        if (instantiatedAnimGroups.Count > 0)
        {
            for (int i = instantiatedAnimGroups.Count - 1; i >= 0; i--)
            {
                instantiatedAnimGroups[i].RemoveInstantiatedAnimations();
                Destroy(instantiatedAnimGroups[i]);
                instantiatedAnimGroups.RemoveAt(i);
            }
        }

        InstantiateAnimationGroups();
    }

    public void ImmediateOpen()
    {
        ImmediateAnimation(UIAnimType.Open);
    }

    public void ImmediateClose()
    {
        ImmediateAnimation(UIAnimType.Close);
    }
    #endregion

    #region Private Methods
    void ImmediateAnimation(UIAnimType animationType)
    {
        if (instantiatedAnimGroups.Count == 0)
        {
            OnAnimatorDone?.Invoke(this);
            isAnimating = false;
            return;
        }

        StopAnimation();
        ResetDoneCount();
        isAnimating = true;

        foreach (UIAnimationGroup animationGroup in instantiatedAnimGroups)
        {
            animationGroup.OnAnimationGroupDone -= HandleAnimationGroupDone;
            animationGroup.OnAnimationGroupDone += HandleAnimationGroupDone;

            if (animationType == UIAnimType.Open)
                animationGroup.ImmediateOpen();
            else
                animationGroup.ImmediateClose();
        }
    }

    void InstantiateAnimationGroups()
    {
        if (animationGroups.Count == 0) return;

        for (int i = 0; i < animationGroups.Count; i++)
        {
            if (animationGroups[i] == null) continue;

            UIAnimationGroup group = Instantiate(animationGroups[i]);
            group.Initialize(this, rectTransform, canvasGroup, iUISM, IsLooper);
            instantiatedAnimGroups.Add(group);
        }

        if (isAnimating)
        {
            OpenAnimation();
        }

        LogUtilities.Log("Refreshed Animation.", GetType().Name, gameObject);
        isRefreshing = false;
    }

    void ResetDoneCount() => doneAnimating = 0;
    #endregion

#if UNITY_EDITOR
    public void AutoSetReferenceSettings()
    {
        UIStandaloneAnimatorGroup[] groups =
            GetComponentsInParent<UIStandaloneAnimatorGroup>(true);
        standaloneAnimatorGroup = groups.Length > 0 ? groups[0] : null;

        if (rectTransform == null)
        {
            rectTransform = GetComponent<RectTransform>();
        }

        if (AnimationContainsFade())
        {
            if (canvasGroup == null)
            {
                CanvasGroup group = GetComponent<CanvasGroup>();
                if (group == null)
                {
                    group = gameObject.AddComponent<CanvasGroup>();
                }

                canvasGroup = group;
            }
        }
        else
        {
            if (canvasGroup != null)
            {
                DestroyImmediate(canvasGroup);
                canvasGroup = null;
            }
        }
    }

    bool AnimationContainsFade()
    {
        if (animationGroups.Count == 0) return false;

        foreach (UIAnimationGroup group in animationGroups)
        {
            if (group == null) continue;

            foreach (UIAnimationBase animation in group.Animations)
            {
                if (animation == null) continue;

                if (animation is FadeAnimation)
                    return true;
            }
        }

        return false;
    }
#endif
}
