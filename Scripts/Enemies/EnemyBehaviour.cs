using System;
using System.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.AI;



public class EnemyBehaviour : MonoBehaviour
{
    private static readonly int Hash_canAttack = Animator.StringToHash("canAttack");

    [SerializeField] private Transform player;
    [SerializeField] private float WalkSpeed;
    [SerializeField] private float RunSpeed;
    
    [Tooltip("minimum distance of the player when Enemy starts to run")]
    [SerializeField] private float chasingDistance;
    [Tooltip("maximum distance in which enemy is walking")]
    [SerializeField] private float walkDistance;
    

    [SerializeField] private GameObject spottingTrigger;
    [SerializeField] private GameObject chasingArea; //a trigger, defining the area in which the enemy chases the player
    
    
    #region private Variables
    
    private Animator anim;
    private NavMeshPatrol patrol;
    private NavMeshAgent agent;
    
    private bool canAttack;
    private bool inTrigger;

    public bool isSpotted;
    public bool inView;
    public bool isAlive;
    public bool isChasing;
    
    #endregion

    private void Awake()
    {
        isAlive = true;
        patrol = GetComponent<NavMeshPatrol>();
        agent = GetComponent<NavMeshAgent>();
        anim = GetComponentInChildren<Animator>();
        
        spottingTrigger.SetActive(true);
        chasingArea.SetActive(false);
    }

    private void Update()
    {
        anim.SetBool(Hash_canAttack, canAttack);

        UpdateEnemySpeed();

        LookAtPlayer();
        

        if (isSpotted)
        {
            spottingTrigger.SetActive(false);
            chasingArea.SetActive(true);
        }
        else if (!isSpotted)
        {
            spottingTrigger.SetActive(true);
            chasingArea.SetActive(false);
        }
        
    }

    /// <summary>
    /// checks distance between player and enemy and updates the enemies speed
    /// </summary>
    private void UpdateEnemySpeed()
    {
        Vector3 playerPos =  player.position;
        Vector3 enemyPos = gameObject.transform.position;

       float distance = Vector3.Distance(playerPos, enemyPos);

       if (!isAlive) return;
       
       if (distance > chasingDistance && isSpotted)
       {
           agent.speed = RunSpeed;
       }

       if (distance < walkDistance)
       {
           agent.speed = WalkSpeed;
       }
    }

    /// <summary>
    /// Enemy stops moving and stops looking at the player before chasing him
    /// </summary>
    public void SpottingPlayer()
    {
        agent.isStopped = true;
        inView = true;

        StartCoroutine(StopLooking());
        StartCoroutine(StartChasing());
    }

    public void OutOfView()
    {
        StartCoroutine(DelayedOutOfView());
    }

    //waits less than a second before enemy looses the view of the player before canceling everything
    IEnumerator DelayedOutOfView()
    {
        yield return new WaitForSeconds(0.75f);
        StopAllCoroutines();
        
        inView = false;
        agent.isStopped = false;
        
        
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

    IEnumerator StopLooking()
    {
        yield return new WaitForSeconds(1f);
        inView = false;
    }

    
    IEnumerator StartChasing()
    {
        yield return new WaitForSeconds(1.5f);
        StopCoroutine(DelayedOutOfView());
        patrol.SetPlayerTarget();
        isSpotted = true;
    }

    public void LoosingPlayer()
    {
        patrol.StartChasing();
        StartCoroutine(StopSpotting());
    }

    IEnumerator StopSpotting()
    {
        yield return new WaitForSeconds(5f);
        isSpotted = false;
    }

    //stop all the coroutines and target the player
    public void ChasingPlayerAgain()
    {
        StopAllCoroutines();
        patrol.StopAllCoroutines();
        patrol.SetPlayerTarget();
        isSpotted = true;
        
    }

    //same as ChasingPlayerAgain() but enemy turns to Player
    public void ImmediatelyChasingPlayer()
    {
        StopAllCoroutines();
        patrol.StopAllCoroutines();
        patrol.SetPlayerTarget();
        isSpotted = true;
        inView = true;
        StartCoroutine(StopLooking());
    }
    

    public void Attack()
    {
        canAttack = true;
    }
    
    public void StopAttack()
    {
        canAttack = false;
    }

    public void IsDead()
    {
        StopAllCoroutines();
        
        isAlive = false;
        inView = false;
        isSpotted = false;
    }
    
    
}
