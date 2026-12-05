using System;
using UnityEngine;

public class EnemyWeaponDamage : MonoBehaviour
{
    [SerializeField] private float damage;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //check if player is dodging and return if true
            other.GetComponent<PlayerInfo>().TakeDamage(damage);
        }
    }
}
