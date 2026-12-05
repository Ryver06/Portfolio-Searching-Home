using System;
using UnityEngine;

public class Trigger_Damage : MonoBehaviour
{
    /// <summary>
    /// This script is used on Trigger prefabs that get spawned in the world
    /// </summary>
    
    [SerializeField] private float damage;
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<PlayerInfo>().TakeDamage(damage);
        }
    }
}
