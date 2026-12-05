using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class LevelUpManager : MonoBehaviour
{
    #region Inspector
    
    [SerializeField] private PlayerController playerController;
    [SerializeField] private PlayerInfo playerInfo;
    [SerializeField] private WeaponDamage weaponDamage;
    
    [Header("UI")]
    [SerializeField] private TMP_Text tokenUI;
    [SerializeField] private TMP_Text tokenRequiredUI;
   
    [SerializeField] private Button levelUpButton;
    [SerializeField] private Button shopButton;
    [SerializeField] private Button firstLevelUpButton;
    [SerializeField] private Button firstShopButton;
    
    [SerializeField] private GameObject levelUpContainer;
    [SerializeField] private GameObject shopContainer;
    
    [Header("LevelUp Tokens")]
    [SerializeField] private int tokens;
    [Tooltip("the amount needed for 1 level up")]
    [SerializeField] private int requiredAmount;
    [Tooltip("added amount, after level up, to the required amount")]
    [SerializeField] private int addedTokenAmount;
    
    [Header("LevelUp Stats")]
    [Tooltip("adds the amount to maximum of the corresponding stat")]
    [SerializeField] private float addedHealthAmount;
    [SerializeField] private float addedStaminaAmount;
    [SerializeField] private float addedManaAmount;
    [SerializeField] private int addedDamageAmount;

    [Header("Arcane")] 
    [SerializeField] private int addedArcaneDamage;
    [SerializeField] private FireballPool fireballPool;
    
    
    [Header("Cant Level Up")] 
    [Tooltip("Add things you want to happen, if you try to level up without having enough tokens")]
    [SerializeField] private UnityEvent cantLevelUp;


    [Header("Effects")]
    public Animator anim;
    [SerializeField] private  GameObject effect;
    
    
    #endregion

    #region Private Variables
    
    private GameInput inputActions;
    private InputAction selectLeftAction;
    private InputAction selectRightAction;
    
    private UILevelUp _uiLevelUp;
    
    public bool _canLevelUp;
    private bool _isLevelUp;
   

    #endregion


    #region Event Functions
    
    private void Awake()
    {
        inputActions = new GameInput();
        _uiLevelUp = GetComponentInChildren<UILevelUp>();
        
        selectLeftAction = inputActions.UI.SelectLeft;
        selectRightAction = inputActions.UI.SelectRight;
    }

    
    private void OnEnable()
    {
        inputActions.UI.Enable();
        selectLeftAction.performed += SelectLeft;
        selectRightAction.performed += SelectRight;
    }

    private void Update()
    {
        tokenUI.text = tokens.ToString();
        tokenRequiredUI.text = requiredAmount.ToString();
    }

    private void OnDisable()
    {
        inputActions.UI.Enable();
        selectLeftAction.performed -= SelectLeft;
        selectRightAction.performed -= SelectRight;

    }
    
    #endregion

    #region LevelUp
    
    public void LevelUpHealth()
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }
        
        playerInfo.playerMaxHealth += addedHealthAmount;
        playerInfo.Heal(addedHealthAmount);
        
        tokens -= requiredAmount;
        requiredAmount += addedTokenAmount;
        _uiLevelUp.LevelUpHealthUI();
        DaveAnim();

        _isLevelUp = true;
        
        CheckTokenAmount(); //"can I still level up after leveling up?"
    }
    
    public void LevelUp_Stamina()
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }
        
       playerController.LevelUpStamina(addedStaminaAmount);
       tokens -= requiredAmount;
       requiredAmount += addedTokenAmount;
       _uiLevelUp.LevelUpStaminaUI();

       DaveAnim();
        _isLevelUp = true;
       
       

       CheckTokenAmount(); //"can I still level up after leveling up?"
    }

    public void LevelUp_Mana()
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }
        
        playerController.LevelUpMana(addedManaAmount);
        tokens -= requiredAmount;
        requiredAmount += addedTokenAmount;
        _uiLevelUp.LevelUpManaUI();
        DaveAnim();
        _isLevelUp = true;
        
       

        CheckTokenAmount(); //"can I still level up after leveling up?"
    }

    public void LevelUpArcane()
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }
        
        fireballPool.LevelUp_Fireball(addedArcaneDamage);
        
        tokens -= requiredAmount;
        requiredAmount += addedTokenAmount;
        DaveAnim();
        _isLevelUp = true;
        
        

        CheckTokenAmount(); //"can I still level up after leveling up?"
    }

    public void LevelUpDamage()
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }

        weaponDamage.damage += addedDamageAmount;
        
        tokens -= requiredAmount;
        requiredAmount += addedTokenAmount;
        DaveAnim();
        _isLevelUp = true;
        
       

        CheckTokenAmount(); //"can I still level up after leveling up?"
    }


    private void CantLevelUp()
    {
        //add more things if needed
        cantLevelUp.Invoke();
    }
    
     #endregion

    #region Tokens

    public void CheckTokenAmount()
    {
        if (requiredAmount > tokens)
        {
            _canLevelUp = false;
        }
        else if (requiredAmount <= tokens)
        {
            _canLevelUp = true;
        }
    }

    //call this method up when collecting tokens
    public void AddTokens(int amount)
    {
        //play sound
        tokens += amount;
    }
    
    #endregion

    #region potions
    
    public void BuyingPotion(string itemId)
    {
        if (!_canLevelUp)
        {
            CantLevelUp();
            return;
        }
        
        GameState.Instance.Add(itemId, 1);
        
        tokens -= requiredAmount;
        requiredAmount += addedTokenAmount;
        CheckTokenAmount(); //"can I still buy after buying?
    }
    
    #endregion

    #region UI
    
    #region input

    private void SelectLeft(InputAction.CallbackContext ctx)
    {
        levelUpButton.Select();
    }
    
    private void SelectRight(InputAction.CallbackContext ctx)
    {
        shopButton.Select();
    }

    #endregion
    
    public void OpenLevelUp_Menu()
    {
        levelUpContainer.SetActive(true);
        shopContainer.SetActive(false);
        StartCoroutine(DelayedSelect(firstLevelUpButton));
    }
    
    public void OpenShop_Menu()
    {
        shopContainer.SetActive(true);
        levelUpContainer.SetActive(false);
        StartCoroutine(DelayedSelect(firstShopButton));
    }

    
    IEnumerator DelayedSelect(Button button)
    {
        yield return new WaitForSeconds(0.2f);
        button.Select();
    }
    
    public void BackButton()
    {
            EventSystem.current.SetSelectedGameObject(null);
            Effects();
    }
  #endregion


  private void Effects()
  {
      if (_isLevelUp)
      {
          StartCoroutine(EffectTimer());
      }
  }


  IEnumerator EffectTimer()
  {
      effect.SetActive(true);
      yield return new WaitForSeconds(2f);
      effect.SetActive(false);

      _isLevelUp = false;
  }

  private void DaveAnim()
  {
      anim.SetTrigger("LevelUpTrigger");
  }
}
