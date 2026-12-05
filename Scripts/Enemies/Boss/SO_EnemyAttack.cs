using UnityEngine;

[CreateAssetMenu(fileName = "Attack_NAME", menuName = "Shark/Enemy/EnemyAttack")]
public class SO_EnemyAttack : ScriptableObject
{
   
   public int actionId;
   public float possibilityWeight;
   public float minPlayerDistance;
   
   public int damage;
   public float attackForce; //how much the enemy steps forward or back wehn attacking
   public AnimationCurve animationCurve;
   public GameObject prefab_particleEffect;
   public Vector2 attackCooldown;
   

}
