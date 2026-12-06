using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CardiGun;
public class CardDisplay : MonoBehaviour
{
    public Card cardData;

    public Image cardImage;

    public TMP_Text nameText;
    
    public TMP_Text healthText;
    
    public TMP_Text damageText;
    
    public Image[] typeImages;

private Color[] cardColors = {
    Color.red, //Fire
    new Color (0.8f, 0.5f, 0.24f), //Earth
    Color.blue, //Water
    Color.gray9, //Air
    Color.yellow, //Light
    new Color (0.23f,0.06f,0.21f), //Dark

};
private Color[] typeColors = {
    Color.white, //Fire
    new Color (0.8f, 0.5f, 0.24f), //Earth
    Color.blue, //Water
    Color.gray, //Air
    Color.yellow, //Light
    new Color (0.47f,0.0f,0.4f), //Dark

};
    
    void Start()
    {
        UpdateCardDisplay();
    }   
    public void UpdateCardDisplay()
    {
        //Update the main card image color based on the first card type
        cardImage.color = cardColors[(int)cardData.cardtype[0]];

        nameText.text = cardData.cardName;
        healthText.text = cardData.health.ToString();
        damageText.text = $"{cardData.damageMin}-{cardData.damageMax}";
      
      //Update type images
      for (int i = 0; i < typeImages.Length; i++)
      {
        if (i < cardData.cardtype.Count){
          typeImages[i].gameObject.SetActive(true);
          typeImages[i].color = typeColors[(int)cardData.cardtype[i]];
        }
        else{
          typeImages[i].gameObject.SetActive(false);
        }
      }
    }
}