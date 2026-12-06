using UnityEngine;

// Class Name: Cards in Hand Settings
// Description: Stores spacing, squeeze, and scale settings for cards displayed in hand.
// Responsibilities:
// - Provides layout values used to arrange cards in hand.
// Interfaces: None

[System.Serializable]
public class CardsInHandSettings
{
    [SerializeField] float spaceBetweenCards = 1.5f;
    [SerializeField] float minSpaceInSqueeze = 0.3f;
    [SerializeField] float squeezeFactor = 0.15f;
    [SerializeField] int maxCardsBeforeSqueeze = 8;
    [SerializeField] Vector3 cardScaleOnHand = Vector3.one;

    public float SpaceBetweenCards => spaceBetweenCards;
    public float MinSpaceInSqueeze => minSpaceInSqueeze;
    public float SqueezeFactor => squeezeFactor;
    public int MaxCardsBeforeSqueeze => maxCardsBeforeSqueeze;
    public Vector3 CardScaleOnHand => cardScaleOnHand;
}
