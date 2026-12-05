using System.Collections.Generic;
using UnityEngine;

public static class EnemyAttackSelector
{
    public static EnemyAttackSetup GetRandomAttack(List<EnemyAttackSetup> enemyAttacks)
    {
        float totalWeight = 0f;

        foreach (var attack in enemyAttacks)
        {
            totalWeight += attack.enemyAttacks.possibilityWeight;
        }

        float random = Random.Range(0, totalWeight);

        foreach (var attack in enemyAttacks)
        {
            if (random <= attack.enemyAttacks.possibilityWeight)
            {
                return attack;
            }

            random -= attack.enemyAttacks.possibilityWeight;
        }
        
        return null;
    }
}
