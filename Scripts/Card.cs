using System.Collections.Generic;
using UnityEngine;

namespace CardiGun
{
[CreateAssetMenu(fileName = "New Card", menuName = "Cards")]
  public class Card : ScriptableObject
  {
    public string cardName;
    public List<Cardtype> cardtype;
    public int health;
    public int damageMin;
    public int damageMax;
    public List<DamageType> damagetype;
    public Sprite cardImage;

    public enum Cardtype
    {
      Fire,
      Earth,
      Water,
      Air,
      Light,
      Dark
    }

    public enum DamageType
    {
      Physical,
      Fire,
      Earth,
      Water,
      Air,
      Light,
      Dark
    }
  }
}