using UnityEngine;

public class UILevelUp : MonoBehaviour
{
   public RectTransform HealthBarYellow;
   public RectTransform HealthBarRed;
   public RectTransform HealthBarBorder;
   public RectTransform ManaBarBlue;
   public RectTransform ManaBarPurple;
   public RectTransform ManaBarBorder;
   public RectTransform StaminaBar;
   public RectTransform StaminaBarBorder;


   public float addWidth = 100f;

   public void LevelUpHealthUI()
   { 
      HealthBarYellow.sizeDelta += new Vector2(addWidth, 0);
      HealthBarRed.sizeDelta += new Vector2(addWidth, 0);
      HealthBarBorder.sizeDelta += new Vector2(addWidth / 2, 0);
   }
   
   public void LevelUpManaUI()
   { 
      ManaBarBlue.sizeDelta += new Vector2(addWidth, 0);
      ManaBarPurple.sizeDelta += new Vector2(addWidth, 0);
      ManaBarBorder.sizeDelta += new Vector2(addWidth / 2, 0);
      
   }
   
   public void LevelUpStaminaUI()
   { 
      StaminaBar.sizeDelta += new Vector2(addWidth, 0);
      StaminaBarBorder.sizeDelta += new Vector2(addWidth / 2, 0);
      
   }
}
