using System;
using UnityEngine;

public class WeaponDamage : MonoBehaviour
{

    public Transform player;
    public int damage;

    private void OnTriggerEnter(Collider other)
    {
        switch (other.tag)
        {
            case "Enemy":
                other.gameObject.GetComponent<EnemyHealth>().TakeDamage(damage);
                other.GetComponent<HitBehaviour>().Anim_TakeHit(player);
                break;
            
            case "Witch":
                other.gameObject.GetComponent<WitchHealth>().TakeDamage(damage);
                other.GetComponent<WitchHitBehaviour>().Anim_TakeHit(player);
                break;
            
            case "Wall":
                
                break;
            
            case "Boss":
                other.gameObject.GetComponent<BossHealth>().TakeDamage(damage);
                other.GetComponent<Boss_HitBehaviour>().Anim_TakeHit(gameObject.transform);
                break;
            
            case "Untagged":
                
                break;
        }
        /*
        if (other.CompareTag("Enemy"))
        {
            other.GetComponent<EnemyHealth>().TakeDamage(damage);
            other.GetComponent<HitBehaviour>().Anim_TakeHit(player);
        }
        */
    }
}
