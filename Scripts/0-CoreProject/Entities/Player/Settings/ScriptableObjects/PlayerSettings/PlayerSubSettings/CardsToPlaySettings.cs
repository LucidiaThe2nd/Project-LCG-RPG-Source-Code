using UnityEngine;

// Class Name: Cards to Play Settings
// Description: Stores position, spacing, and scale settings for cards selected to play.
// Responsibilities:
// - Provides layout values used to arrange selected cards.
// Interfaces: None

[System.Serializable]
public class CardsToPlaySettings
{
    [SerializeField] float spaceBetweenCardsPlay = 0.7f;
    [SerializeField] Vector3 selectedCardsStartPos = new(-5.69000006f, 0.800000012f, 0);
    [SerializeField] Vector3 selectedCardsScale = Vector3.one * 0.57f;

    public float SpaceBetweenCardsPlay => spaceBetweenCardsPlay;
    public Vector3 SelectedCardsStartPos => selectedCardsStartPos;
    public Vector3 SelectedCardsScale => selectedCardsScale;
}
