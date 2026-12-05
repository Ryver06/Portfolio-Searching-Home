using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Serialization;

[RequireComponent(typeof(NavMeshAgent))]
[RequireComponent(typeof(Rigidbody))]
public class BossNavigation : MonoBehaviour
{
    public enum BossMoveState { Idle, Move, BlockMovement}
    
    public enum BossActionState { Default, Attack, StrongAttack, Roll, Dash }
    
    public enum BossAttackState { CanNotAttack = 0, CanAttack = 1 }
    
    public enum BossStatusState { Default = 0, Waiting = 1, Exhausted = 2, Hit = 3}
    
    private static int Hash_MovementValue = Animator.StringToHash("MovementValue");
    private static int Hash_ActionTrigger = Animator.StringToHash("ActionTrigger");
    private static int Hash_ActionId = Animator.StringToHash("ActionId");

    #region Inspector Variables
    
    #region States

    [Header("States")] 
    [SerializeField] private BossMoveState bossMoveState;
    [SerializeField] private BossActionState bossActionState;
    [SerializeField] private BossStatusState bossStatusState;
    [SerializeField] private BossAttackState bossAttackState;
    
    #endregion
    
    #region Attack Setup
    [Header("Attack Setup")]
    [SerializeField] private float meleeAttackRange = 2f;
    [SerializeField] private float rangeAttackRange = 7f;
    
    #endregion
    
    #region Navigation Setup
    [Header("Navigation")]
    [SerializeField] private float walkingSpeed = 5f;
    [SerializeField] private float chargeSpeed = 7f;
    [SerializeField] private float decelerate = 5f;
    [SerializeField] private float accelerate = 8f;
    
    [Header("Navigation Moveset")]
    [SerializeField] private float attackCheckTimer = .2f;
    [SerializeField] private Vector2 attackIdleTimer = new Vector2(1, 2);
    [SerializeField] private Vector2 moveTimer = new Vector2(5, 7);
    [SerializeField] private Vector2 idleTimer = new Vector2(5, 7);
    
    #endregion
    
    #region Animation
    [Header("Animation")]
    [SerializeField] private Animator animator;
    
    #endregion
    
    [Header("Target")]
    [SerializeField] private Transform target;
    
    [Header("Gizmos")]
    [SerializeField] private bool showGizmo;
    
    #endregion

    #region Private Variables
    
    private NavMeshAgent _navMeshAgent;
    private Rigidbody _rb;
    private EnemyAttacks _enemyAttacks;

    private BossMoveState _lastBossMoveState;
    

    public float _currentAttackIdleTimer;
    public float _currentMoveTimer;
    public float _currentNewCycleTimer; //TODO Set CycleTimer to 0
    
    public float _currentAttackCheckDuration;
    public float _currentAttackIdleDuration;
    public float _currentMovementDuration;
    public float _currentWaitingDuration;

    private bool _isDead;
    // if (_currentTime >= _currentDuration) <- Abfragen
    #endregion

    #region Unity Event Functions
    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _navMeshAgent = GetComponent<NavMeshAgent>();
        _enemyAttacks = GetComponent<EnemyAttacks>();
        
        _navMeshAgent.updatePosition = false;
        _navMeshAgent.updateRotation = false;
        _navMeshAgent.speed = walkingSpeed;
        _navMeshAgent.stoppingDistance = meleeAttackRange;

        _currentAttackIdleDuration = Random.Range(attackIdleTimer.x, attackIdleTimer.y);
        _currentMovementDuration = Random.Range(moveTimer.x, moveTimer.y);
        _currentWaitingDuration = Random.Range(idleTimer.x, idleTimer.y);
        _currentAttackCheckDuration = attackCheckTimer;


    }

    private void Update()
    {
        float deltaTime = Time.deltaTime;
        
        UpdateMovement(deltaTime);
        UpdateAttack(deltaTime);
        animator.SetFloat(Hash_MovementValue, _navMeshAgent.velocity.magnitude);
    }

    private void FixedUpdate()
    {
        if (!_navMeshAgent.enabled || bossActionState != BossActionState.Default)
            return;

        Vector3 desired = _navMeshAgent.desiredVelocity;
        desired.y = 0f;

        if (desired.sqrMagnitude > 0.001f)
        {
            Vector3 move = desired * Time.fixedDeltaTime;
            _rb.MovePosition(_rb.position + move);
            
            Quaternion targetRot = Quaternion.LookRotation(desired.normalized, Vector3.up);
            Quaternion newRot = Quaternion.RotateTowards(
                _rb.rotation,
                targetRot,
                _navMeshAgent.angularSpeed * Time.fixedDeltaTime
            );
            _rb.MoveRotation(newRot);
        }

        _navMeshAgent.nextPosition = _rb.position;
    }
    
    #endregion
    
    #region Navigation

    private void StopNavMeshAgent(bool value)//TODO bearbeiten (Beschleunigung)
    {
        _navMeshAgent.isStopped = value;//TODO bearbeiten (Beschleunigung)
    }
    
    #endregion
    
    #region Movement

    private void UpdateMovement(float deltaTime)
    {
        if (_isDead) return;
        
        switch (bossMoveState)
        {
            case BossMoveState.Idle:
                DecelerateToStop(deltaTime);
                BeginNewMovementCycle(deltaTime);
                break;

            case BossMoveState.Move:
                UpdateMovementTimer(deltaTime);
                
                MoveWithAcceleration(walkingSpeed, deltaTime);
                MoveToTarget(deltaTime);
                break;
            
            case BossMoveState.BlockMovement:
                StopImmediately();
                break;
        }
    }

    private void BeginNewMovementCycle(float deltaTime)
    {
        if (_isDead) return;
        _currentNewCycleTimer += deltaTime;

        if (_currentNewCycleTimer > _currentWaitingDuration)
        {
            StopNavMeshAgent(false);//TODO bearbeiten (Beschleunigung)
            
            _currentNewCycleTimer = 0;
            SetBossMoveState(BossMoveState.Move); //TODO eventuell anpassen
            _currentMovementDuration = Random.Range(moveTimer.x, moveTimer.y);
        }
    }
    
    private void DecelerateToStop(float deltaTime)
    {
        if (_navMeshAgent.speed == 0) return;
        
        _navMeshAgent.speed = Mathf.Lerp(_navMeshAgent.speed, 0, deltaTime * decelerate);

        if (_navMeshAgent.speed < 0.1f)
        {
            _navMeshAgent.speed = 0;
            StopNavMeshAgent(true);
        }
    }


    private void StopImmediately(bool changeSpeed = false)
    {
        StopNavMeshAgent(true);
        
        if(changeSpeed)
            _navMeshAgent.speed = 0;
    }

    private void MoveWithAcceleration(float targetSpeed, float deltaTime)
    {
        if (_navMeshAgent.speed == targetSpeed) return;
        
        _navMeshAgent.speed = Mathf.Lerp(_navMeshAgent.speed, targetSpeed, deltaTime * accelerate);
        
        if (targetSpeed - _navMeshAgent.speed < 0.1f)
        {
            _navMeshAgent.speed = targetSpeed;
        }
    }

    private void MoveToTarget(float deltaTime)
    {
        _navMeshAgent.destination = target.position;
    }
    
    private void UpdateMovementTimer(float deltaTime)
    {
        _currentMoveTimer += deltaTime;

        if (_currentMoveTimer > _currentMovementDuration)
        {
            //StopNavMeshAgent(true); //todo set to deceleration
            
            _currentMoveTimer = 0;
            SetBossMoveState(BossMoveState.Idle); //TODO eventuell anpassen
            _currentWaitingDuration = Random.Range(idleTimer.x, idleTimer.y);
        }
    }

    
    public int GetCurrentState()
    {
        return (int) bossMoveState;
    }

    #endregion

    #region Attack

    private void UpdateAttack(float deltaTime)
    {
        if (_isDead) return;
        
        switch (bossActionState)
        {
            case BossActionState.Default:
                _currentAttackCheckDuration += deltaTime;

            if (_currentAttackCheckDuration > attackCheckTimer)
            {
                switch (bossAttackState)
                {
                    case BossAttackState.CanNotAttack:
                        //#TODO - schneller zum player laufen 
                        break;

                    case BossAttackState.CanAttack:

                        _currentAttackCheckDuration = 0;
                        
                        EnemyAttackSetup currentAttack = _enemyAttacks.GetRandomAttack();

                        if (currentAttack == null) return;
                        
                        //Boss is able to attack
                        SetBossActionState(BossActionState.Attack);
                        _lastBossMoveState = bossMoveState;
                        SetBossMoveState(BossMoveState.BlockMovement);
                        
                        AnimationAction(currentAttack.enemyAttacks.actionId);
                        break;
                }
            }
            break;
            
            case BossActionState.Attack:
                
                break;
        }
    }

    #endregion
    
    #region State Methods
    
    public void SetBossMoveState(BossMoveState newState)
    {
        bossMoveState = newState;
    }
    
    public void SetBossActionState(BossActionState newState)
    {
        bossActionState = newState;
    }
    
    public void SetBossAttackState(int newState)
    {
        bossAttackState = (BossAttackState)newState;
    }
    
    
    public BossMoveState GetBossMoveState()
    {
        return bossMoveState;
    }
    
    public BossAttackState GetBossAttackState()
    {
        return bossAttackState;
    }
    
    public BossActionState GetBossActionState()
    {
        return bossActionState;
    }
    
    
    #endregion

    #region Animation

    /// <summary>
    /// Triggers a generic action animation by id.
    /// </summary>
    /// <param name="actionId">Id of the action to play.</param>
    public void AnimationAction(int actionId)
    {
        animator.SetTrigger(Hash_ActionTrigger);
        animator.SetInteger(Hash_ActionId, actionId);
    }


    public void AnimationEndAttack()
    {
        SetBossActionState(BossActionState.Default);
        SetBossMoveState(_lastBossMoveState);

        if (_lastBossMoveState == BossMoveState.Move)
        {
            _navMeshAgent.speed = 0;
            StopNavMeshAgent(false);
        }
    }

    #endregion


    public void Death()
    {
        _isDead = true;
        _navMeshAgent.isStopped = true;
        _navMeshAgent.speed = 0;
        
        animator.SetLayerWeight(1, 0);
        animator.SetLayerWeight(0, 1);
    }
}
