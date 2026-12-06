using System;
using System.Collections.Generic;
using UnityEngine;

// Class Name: UI Standalone Animator Group
// Description: Coordinates open and close animations for standalone UI animators in its hierarchy.
// Responsibilities:
// - Tracks standalone animators that register with this group at runtime.
// - Plays and stops animations across registered animators.
// - Reports when all registered animators finish an animation.
// Interfaces: None
[DisallowMultipleComponent]
public class UIStandaloneAnimatorGroup : MonoBehaviour
{
    #region Fields
    [SerializeField] List<IUIAnimator> animators = new();
    [SerializeField] List<IUIAnimator> loopers = new();

    [Header("Debug Values")]
    [Tooltip("Number of animators that have completed their animations.")]
    [SerializeField] int doneAnimating = 0;
    #endregion

    #region Class Events
    public event Action<UIStandaloneAnimatorGroup> OnAnimatorGroupDone;
    #endregion

    #region Event Callbacks
    void HandleAnimatorDone(IUIAnimator animator)
    {
        doneAnimating++;

        if (doneAnimating == animators.Count)
        {
            OnAnimatorGroupDone?.Invoke(this);
        }

        animator.OnAnimatorDone -= HandleAnimatorDone;
    }
    #endregion

    #region Public Methods
    public void OpenAnimation()
    {
        if (animators.Count == 0)
        {
            OnAnimatorGroupDone?.Invoke(this);
            return;
        }

        doneAnimating = 0;

        foreach (IUIAnimator animator in animators)
        {
            animator.OnAnimatorDone += HandleAnimatorDone;
            animator.OpenAnimation();
        }

        foreach (IUIAnimator looper in loopers)
        {
            looper.OpenAnimation();
        }
    }

    public void CloseAnimation()
    {
        if (animators.Count == 0)
        {
            OnAnimatorGroupDone?.Invoke(this);
            return;
        }

        doneAnimating = 0;

        foreach (IUIAnimator animator in animators)
        {
            animator.OnAnimatorDone += HandleAnimatorDone;
            animator.CloseAnimation();
        }
    }

    public void StopAnimation()
    {
        if (animators.Count == 0) return;

        doneAnimating = 0;

        foreach (IUIAnimator animator in animators)
        {
            animator.OnAnimatorDone -= HandleAnimatorDone;
            animator.StopAnimation();
        }
    }

    public void RegisterAnimator(IUIAnimator animator)
    {
        if (!animators.Contains(animator) && !animator.IsLooper)
        {
            animators.Add(animator);
        }
        else if (!loopers.Contains(animator) && animator.IsLooper)
        {
            loopers.Add(animator);
        }
    }

    public void UnregisterAnimator(IUIAnimator animator)
    {
        if (animators.Contains(animator) && !animator.IsLooper)
        {
            animators.Remove(animator);
        }
        else if (loopers.Contains(animator) && animator.IsLooper)
        {
            loopers.Remove(animator);
        }
    }
    #endregion
}
