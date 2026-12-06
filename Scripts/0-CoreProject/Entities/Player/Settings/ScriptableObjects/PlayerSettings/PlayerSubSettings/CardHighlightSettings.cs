using UnityEngine;

// Class Name: Card Highlight Settings
// Description: Stores the hover and selected offsets used to highlight hand cards.
// Responsibilities:
// - Provides highlight offsets for cards in the hand.
// Interfaces: None

[System.Serializable]
public class CardHighlightSettings
{
    [SerializeField] float leftHoverOffset = -1f;
    [SerializeField] float selectedYOffset = 1.5f;
    [SerializeField] float rightHoverOffset = 1f;
    [SerializeField] float selectedZOffset = 1f;

    public float LeftHoverOffset => leftHoverOffset;
    public float SelectedYOffset => selectedYOffset;
    public float RightHoverOffset => rightHoverOffset;
    public float SelectedZOffset => selectedZOffset;
}
