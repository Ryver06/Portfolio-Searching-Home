using UnityEngine;
using UnityEngine;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.UI;
public class WitchHealth : MonoBehaviour
{
    private static readonly int Hash_DeathTrigger = Animator.StringToHash("DeathTrigger");
    //private static readonly int Hash_CangetHit = Animator.StringToHash("canGetHit");

    #region Spectator
    [Header("Scripts")]
    [SerializeField] private WitchBehaviour witch; //awake get Component didnt work
    
    [Header("health")]
    public int enemyHealth;
    public int maxHealth;
    
    [Header("Ui")] 
    [SerializeField] private Image healthBar_fixed;
    [SerializeField] private Image healthBar_smooth;
    [SerializeField] private float healthBarSpeed = .3f;
    
    [Header("events")]
    public UnityEvent onDeath;
    public UnityEvent immediately;
    
    [SerializeField] private Animator animator;
    
    #endregion

    #region Private Variables
    
    private bool isAlive;
    private bool firstTimeTakingDamage;
   
    
    
  #endregion

    private void Awake()
    {
        
        animator.GetComponentInChildren<Animator>();
        
        enemyHealth = maxHealth;
        
        isAlive = true;
        
        
    }

    private void Update()
    {
        

        CheckWitchHealth();
        
        if (firstTimeTakingDamage)
        {
            witch.ImmediatelyChasingPlayer();
        }
    }

    public void TakeDamage(int dmg)
    {
        if (!isAlive) return;
        
        
        enemyHealth -= dmg;
        firstTimeTakingDamage = true;
       
        float targetFillAmount = (float)enemyHealth / maxHealth;
        healthBar_fixed.fillAmount = targetFillAmount;
                
        StartCoroutine(UpdateHealthbar(targetFillAmount));

       if (enemyHealth <= 0)
       { 
           
           isAlive = false;
           immediately.Invoke();

           StartCoroutine(Death());
       }
    }

    public void Healing(int heal)
    {
        if (!isAlive) return;

        enemyHealth += heal;
        
        float targetFillAmount = (float)enemyHealth / maxHealth;
        healthBar_fixed.fillAmount = targetFillAmount;
                
        StartCoroutine(UpdateHealthbar(targetFillAmount));

        if (enemyHealth > maxHealth)
        {
            enemyHealth = maxHealth;
        }

    }

    /// <summary>
    /// if witch is low, she can heal herself
    /// </summary>
    private void CheckWitchHealth()
    {
        if (enemyHealth <= maxHealth / 2)
        {
            witch.minAttackId = 1;
        }
        else
        {
            witch.minAttackId = 2;
        }
    }

    IEnumerator Death()
    {
        animator.SetLayerWeight(1,0);
        animator.SetLayerWeight(0, 1);
        
        animator.SetLayerWeight(1, 0f);
        animator.SetLayerWeight(0, 1f); //just in case because it doesn't always work
        yield return new WaitForSeconds(1f);
        animator.SetTrigger(Hash_DeathTrigger);
        
        yield return new WaitForSeconds(2f);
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
