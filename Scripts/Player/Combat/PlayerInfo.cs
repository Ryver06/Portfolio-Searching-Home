using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class PlayerInfo : MonoBehaviour
{
        public static PlayerInfo Instance;
        private static readonly int Hash_DeathTrigger = Animator.StringToHash("DeathTrigger");
    
        public Animator anim;
        public float playerHealth;
        public float playerMaxHealth;
        private bool isAlive;
        
        [Header("Events")]
        public UnityEvent onDeath;
        public UnityEvent onHealed;
    
        [Header("Ui")] 
        [SerializeField] private Image healthBar_fixed;
        [SerializeField] private Image healthBar_smooth;
        
        [SerializeField] private float healthBarSpeed = .3f;
        
        private Coroutine coroutineHealthBar;
        
        private bool invulnerable;
        
        [Header("Respawn Settings")]
        public int respawnHealth = 20;
        public float respawnDelay = 1f;
    
        [SerializeField] private GameObject respawnFXPrefab;
    
        private Vector3 respawnPosition;
        private Rigidbody rb;
    
        [HideInInspector]
        public bool death = false;

        
        private void Awake()
        {
            Instance = this;
            isAlive = true;
            invulnerable = false;
            playerHealth = playerMaxHealth;
        }
        
        void Start()
        {
            rb = GetComponent<Rigidbody>();
            UpdateHealthUI();
        }
    
        public void TakeDamage(float damage)
        {
            if (!isAlive) return;

            if (!invulnerable)
            {
                playerHealth -= damage;
            }
            
            FindObjectOfType<HitEffect>().PlayHit();
            FindObjectOfType<CameraShake>().ShakeCamera();
            
            float targetFillAmount = (float)playerHealth / playerMaxHealth;
            healthBar_fixed.fillAmount = targetFillAmount;
                
            StartCoroutine(UpdateHealthbar(targetFillAmount));
    
            if (playerHealth <= 0)
            {
                anim.SetTrigger(Hash_DeathTrigger);
                isAlive = false;
                death = true;
                onDeath.Invoke();
            }
            
            UpdateHealthUI();
        }

        public void Heal(float heal)
        {
            if (!isAlive) return;

            playerHealth += heal;
            
            //if during healing, the health goes over the max health, set it back to the max health amount
            if (playerHealth >= playerMaxHealth)
            {
                playerHealth = playerMaxHealth;
            }
            
            float targetFillAmount = (float)playerHealth / playerMaxHealth;
            healthBar_fixed.fillAmount = targetFillAmount;
            
        }

        public void IsInvulnerable()
        {
            invulnerable = true;
        }
        
        public void IsNotInvulnerable()
        {
            invulnerable = false;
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

        public void UseHealthPotion(float amount)
        {
            if (playerHealth == playerMaxHealth) return;
            
            Heal(amount);
          
        }
        
        public void RespawnButton()
        {
            if (!death) return;

            invulnerable = false;
        
            death = false;

            rb.constraints = RigidbodyConstraints.FreezeRotation;
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            playerHealth = respawnHealth;
            UpdateHealthUI();

            RespawnManager.Instance.RespawnPlayer(gameObject);
            StartCoroutine(RespawnCoroutine());
            
            PauseWorld.Instance.CloseAll();
        
            EnemyRespawner[] respawners = FindObjectsOfType<EnemyRespawner>();
            foreach (var r in respawners)
            {
                r.Respawn();
            }


            Debug.Log("Player respawned");
        }
        
        private IEnumerator RespawnCoroutine()
        {
            //yield return new WaitForSeconds(respawnDelay);
        
           // transform.position = respawnPosition; //teleport to where you died
        
            rb.constraints = RigidbodyConstraints.FreezeRotation; //unfreeze with freezed rotation bc player acts posessed
            rb.linearVelocity = Vector3.zero; //reset motion
            rb.angularVelocity = Vector3.zero;


            playerHealth = respawnHealth; //heal back to max
            death = false;
            isAlive = true;

            UpdateHealthUI();
        
            GameObject fx = Instantiate(respawnFXPrefab, transform.position, Quaternion.identity);
            Destroy(fx, 3f);
        
            onHealed?.Invoke();
        
            Debug.Log($"Player respawned with {respawnHealth} HP.");
            yield return null;
        }
        
        private void UpdateHealthUI()
        {
            float targetFill = (float)playerHealth / playerMaxHealth;
            healthBar_fixed.fillAmount = targetFill;

            if (coroutineHealthBar != null)
                StopCoroutine(coroutineHealthBar);

            coroutineHealthBar = StartCoroutine(UpdateHealthbar(targetFill));
        }
        
        public float GetCurrentHealth() => playerHealth;
        public float GetMaxHealth() => playerMaxHealth;
    
}
