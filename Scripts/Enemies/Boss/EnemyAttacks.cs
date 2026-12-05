using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class EnemyAttacks : MonoBehaviour
{
    public ParticleSystem weaponFx;
    private BossNavigation _bossNavigation;
    private GameObject _currentAttackFx;
    public GameObject CurrentAttackFx => _currentAttackFx;
    
    [FormerlySerializedAs("enemeyAttacks")] public EnemyAttackSetup[] enemyAttacks;
    
    List<EnemyAttackSetup> _readyAttacks;
    
    public int _currentDamage;
    private void Awake()
    {
        _readyAttacks = new List<EnemyAttackSetup>();
        _bossNavigation = GetComponent<BossNavigation>();
        
        SetAttackTimer();
    }

    private void Update()
    {
        if (_bossNavigation.GetBossActionState() != BossNavigation.BossActionState.Default) return;

        UpdateAttackTimer();
    }

    public void StartAttack()
    {
        //SO_EnemyAttack currentAttack = EnemyAttackSelector.GetRandomAttack(enemyAttacks);
        if(weaponFx)
            weaponFx.Play();
    }
    
    public void EndAttack()
    {
        if(weaponFx)
            weaponFx.Stop();
        
        _bossNavigation.AnimationEndAttack();
    }
    
    public void HitPlayer()
    {
        
    }

    public EnemyAttackSetup GetRandomAttack()
    {
        if (_readyAttacks.Count < 1) return null;
        
        EnemyAttackSetup randomAttack = EnemyAttackSelector.GetRandomAttack(_readyAttacks);
        
        if(randomAttack == null) 
        {
            print("No Attack Ready");
            return null;
        }
        
        _currentDamage = randomAttack.enemyAttacks.damage;
        _currentAttackFx = randomAttack.enemyAttacks.prefab_particleEffect;

        _readyAttacks.Remove(randomAttack);
        UpdateAttackTime(randomAttack);
        
        return randomAttack;
    }

    public void SetAttackTimer()
    {
        for (int i = 0; i < enemyAttacks.Length; i++)
        {
            enemyAttacks[i].cooldownTime = Random.Range(
                enemyAttacks[i].enemyAttacks.attackCooldown.x, 
                enemyAttacks[i].enemyAttacks.attackCooldown.y
                );
        }
    }

    private void UpdateAttackTimer()
    {
        for (int i = 0; i < enemyAttacks.Length; i++)
        {
            if (enemyAttacks[i].cooldownTime < 0) continue;
            
            enemyAttacks[i].cooldownTime -= Time.deltaTime;

            if (enemyAttacks[i].cooldownTime <= 0)
            {
                _readyAttacks.Add(enemyAttacks[i]);
            }
        }
    }
    
    private void UpdateAttackTime(EnemyAttackSetup enemyAttackSetup)
    {
        enemyAttackSetup.cooldownTime = Random.Range(
            enemyAttackSetup.enemyAttacks.attackCooldown.x, 
            enemyAttackSetup.enemyAttacks.attackCooldown.y
            );
    }
}

[Serializable]
public class EnemyAttackSetup
{
    public float cooldownTime;
    public SO_EnemyAttack enemyAttacks;
}
