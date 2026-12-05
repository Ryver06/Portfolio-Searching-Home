using System;
using System.Collections;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

enum EnemyMovement
{
    Idle,
    Walk,
    Run,
    Attacking,
    BlockMovement
}

public class WitchBehaviour : MonoBehaviour
{
    private static readonly int Hash_AttackTrigger = Animator.StringToHash("AttackTrigger");
    private static readonly int Hash_AttackId = Animator.StringToHash("AttackId");
    
    [Header("Movement")]
    [SerializeField] private Transform player;
    [SerializeField] private float walkSpeed;
    [SerializeField] private float runSpeed;

    [Header("Stopping")]
    [SerializeField] private float patrolStoppingDistance;
    [SerializeField] private float playerStoppingDistance;

    [Header("Attack")] 
    public int minAttackId;
    [SerializeField] private int maxAttackId;
    
    
    

    
    #region private Variables
    
     private Animator anim;
    private NavMeshPatrol patrol;
    private NavMeshAgent agent;
    
    public bool canAttack;
    public bool inTrigger;
    private bool isAlive;
    private bool isSpotted;
    private bool rotate;
    private bool inView;

    [SerializeField] private EnemyMovement enemyMovement;
    
    #endregion

    private void Awake()
    {
        isAlive = true;
        
        patrol = GetComponent<NavMeshPatrol>();
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();

        agent.stoppingDistance = patrolStoppingDistance;
        
        
    }

    private void Update()
    {
        LookAtPlayer();
        UpdateMovement();
        
    }
    
  

  
    
    
    /// <summary>
    /// Enemy slowly turns to look at the player
    /// </summary>
    private void LookAtPlayer()
    {
        if (inView && isAlive)
        {
            Vector3 lookDirection = player.position - gameObject.transform.position;
            lookDirection.Normalize();

            var lookRotation = Quaternion.LookRotation(lookDirection);

            gameObject.transform.rotation =
                Quaternion.Slerp(gameObject.transform.rotation, lookRotation, 2f * Time.deltaTime);
        }
    }

    public void StartSpottingPlayer()
    {
        inView = true;
        agent.isStopped = true;
        StartCoroutine(SpotPlayer());
    }

    IEnumerator SpotPlayer()
    {
        yield return new WaitForSeconds(3f);
        patrol.SetPlayerTarget();
        agent.stoppingDistance = playerStoppingDistance;
        isSpotted = true;
    }
    
    //enemy loses player if he leaves spotting trigger early enough
    public void OutOfSpottingTrigger()
    {
        StartCoroutine(StopSpottingPlayer());
    }

    IEnumerator StopSpottingPlayer()
    {
        yield return new WaitForSeconds(2f);
        StopAllCoroutines();
        inView = false;
        agent.isStopped = false;
        isSpotted = false;
    }
    
    IEnumerator StopLooking()
    {
        yield return new WaitForSeconds(1f);
        inView = false;
    }
    
    public void StartAttacking()
    {
        canAttack = true;
        inTrigger = true;
        agent.isStopped = true;
        StartCoroutine(Attack());
    }

    public void StopAttacking()
    {
        canAttack = false;
        inTrigger = false;
        agent.isStopped = false;
        anim.SetInteger(Hash_AttackId, 0);
        enemyMovement = EnemyMovement.Walk;
        

        StopCoroutine(Attack());
    }

    public void CheckCanAttack()
    {
        if (inTrigger)
        {
          StartAttacking();  
        }
    }

    //goes through this loop until you leave the attack area
    IEnumerator Attack()
    {
        Debug.Log("Start Attack Routine");
        if (canAttack)
        {
            int attackId = Random.Range(minAttackId,maxAttackId);
                
            anim.SetTrigger(Hash_AttackTrigger);
            anim.SetInteger(Hash_AttackId, attackId);
            enemyMovement = EnemyMovement.Attacking;
            Debug.Log("Attack Animation");
            
        }

        yield return new WaitForSeconds(3f);
        //enemyMovement = EnemyMovement.Walk;
        StartCoroutine(Attack());
    }
    
    public void ImmediatelyChasingPlayer()
    {
        StopAllCoroutines();
        patrol.StopAllCoroutines();
        patrol.SetPlayerTarget();
        isSpotted = true;
        inView = true;
        StartCoroutine(StopLooking());
    }


    private void UpdateMovement()
    {
        if (enemyMovement == EnemyMovement.BlockMovement) return;
       
        
        switch (enemyMovement)
        {
            case EnemyMovement.Idle:
               //not sure what should go here yet
                //maybe waiting a moment and then go back to walk?
                break;
            
            case EnemyMovement.Walk:
                agent.isStopped = false;
                agent.speed = walkSpeed;
                break;
            
            case EnemyMovement.Run:
                agent.isStopped = false;
                agent.speed = runSpeed;
                
                break;
            
            case EnemyMovement.Attacking:
                agent.isStopped = true;
                agent.speed = 0;
                
                break;
        }
    }

    public void InView()
    {
        StartCoroutine(ViewTimer());
    }

    IEnumerator ViewTimer()
    {
        inView = true;
        yield return new WaitForSeconds(2f);
        inView = false;
    }
    
    public void IsDead()
    {
        StopAllCoroutines();
        
        /*
        anim.SetLayerWeight(1, 0f);
        anim.SetLayerWeight(0, 1f);
        */
        
        isAlive = false;
        inView = false;
        isSpotted = false;
    }
    
}
