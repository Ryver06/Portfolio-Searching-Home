using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class BossHealth : MonoBehaviour
{
    public float enemyHealth;
    public float enemyMaxHealth;
    public UnityEvent onDeath;
    public UnityEvent immediately;
    private bool isAlive;
    public Animator animator;
    private static readonly int Hash_DeathTrigger = Animator.StringToHash("DeathTrigger");
    private static readonly int Hash_CanGetHit = Animator.StringToHash("canGetHit");

    
    [Header("Ui")] 
    [SerializeField] private Image healthBar_fixed;
    [SerializeField] private Image healthBar_smooth;
        
    [SerializeField] private float healthBarSpeed = .3f;
    private bool _canGetHit;
    private void Awake()
    {
        isAlive = true;
        animator = GetComponentInChildren<Animator>();
        enemyHealth = enemyMaxHealth;
        _canGetHit = true;
    }

    private void Update()
    {
        animator.SetBool(Hash_CanGetHit, _canGetHit);
    }

    public void TakeDamage(int dmg)
    {
        if (!isAlive) return;
        
        
        enemyHealth -= dmg;
        
        float targetFillAmount = (float)enemyHealth / enemyMaxHealth;
        healthBar_fixed.fillAmount = targetFillAmount;
                
        StartCoroutine(UpdateHealthbar(targetFillAmount));

        if (enemyHealth <= 0)
        { 
            
            isAlive = false;
            _canGetHit = false;
            immediately.Invoke();
            

            StartCoroutine(Death());
        }
    }
    
    IEnumerator Death()
    {
        animator.SetLayerWeight(1, 0f);
        animator.SetLayerWeight(0, 1f);
        
        yield return new WaitForSeconds(1f);
        
        animator.SetLayerWeight(1, 0f);
        animator.SetLayerWeight(0, 1f); //just in case because it doesn't always work
        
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
