using System;
using System.Collections;
using NUnit.Framework.Constraints;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class EnemyHealth : MonoBehaviour
{
    public static EnemyHealth Instance; //respawner
    
    private static readonly int Hash_DeathTrigger = Animator.StringToHash("DeathTrigger");
    private static readonly int Hash_CangetHit = Animator.StringToHash("canGetHit");

    #region Spectator
    public EnemyBehaviour enemy;
    
    [Header("Ui")] 
    [SerializeField] private Image healthBar_fixed;
    [SerializeField] private Image healthBar_smooth;
    [SerializeField] private float healthBarSpeed = .3f;
    
    [Header("health")]
    public int enemyHealth;
    public int maxHealth;
    
    [Header("events")]
    public UnityEvent onDeath;
    public UnityEvent immediately;
    
    [Header("respawn")]
    private bool invulnerable = false;
    
    public Animator animator;
    
    #endregion

    #region Private Variables
    
    
    private bool isAlive;
    private bool firstTimeTakingDamage;
    private bool canGetHit;
    
    
  #endregion

    private void Awake()
    {
        Instance = this;
        
        animator.GetComponentInChildren<Animator>();
        enemy.GetComponent<EnemyBehaviour>();
        enemyHealth = maxHealth;
        
        isAlive = true;
        canGetHit = true;
        
    }

    private void Update()
    {
        animator.SetBool(Hash_CangetHit, canGetHit);
        
        
        if (firstTimeTakingDamage)
        {
            enemy.ImmediatelyChasingPlayer();
        }
    }

    public void TakeDamage(int dmg)
    {
        if (invulnerable) return; //RESPAWN
        
        if (!isAlive) return;
        
        
        enemyHealth -= dmg;
        firstTimeTakingDamage = true;
        
        float targetFillAmount = (float)enemyHealth / maxHealth;
        healthBar_fixed.fillAmount = targetFillAmount;
                
        StartCoroutine(UpdateHealthbar(targetFillAmount));
       

       if (enemyHealth <= 0)
       { 
           invulnerable = true;//RESPAWN
           animator.SetTrigger(Hash_DeathTrigger);
           isAlive = false;
           canGetHit = false;
           immediately.Invoke();

           StartCoroutine(Death());
       }
    }

    public void Healing(int heal)
    {
        if (!isAlive) return;

        enemyHealth += heal;

        if (enemyHealth > maxHealth)
        {
            enemyHealth = maxHealth;
        }

    }
    
    public void SetToFullHealth() //respawn ui
    {
        enemyHealth = maxHealth;
        invulnerable = false;
        isAlive = true;

        float targetFill = (float)enemyHealth / maxHealth;
       // healthBar_fixed.fillAmount = targetFill;

        StartUpOtherScripts();
    }
    
    void StartUpOtherScripts()
    {
        // if (poisonShroomEnemy != null)
        //    poisonShroomEnemy.gameObject.SetActive(true);
        
    }

   

    IEnumerator Death()
    {
        yield return new WaitForSeconds(3f);
        onDeath.Invoke();
    }
    
    private IEnumerator UpdateHealthbar(float targetFillAmount) 
    {
        float elapsed = 0;
        float currentFillAmount = healthBar_smooth.fillAmount;
    
        while (elapsed < healthBarSpeed)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = elapsed / healthBarSpeed;
    
            float currentFill = Mathf.Lerp(currentFillAmount, targetFillAmount, t); 
            healthBar_smooth.fillAmount = currentFill;
            yield return null;
        }
    
        healthBar_smooth.fillAmount = targetFillAmount;
    }
}
