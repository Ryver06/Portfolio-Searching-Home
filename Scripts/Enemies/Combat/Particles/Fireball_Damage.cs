using System;
using System.Collections;
using UnityEngine;

public class Fireball_Damage : MonoBehaviour
{
    [SerializeField] private float damage;
    
    [SerializeField] private GameObject explosion;
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            explosion.SetActive(false);
            
            explosion.transform.position = gameObject.transform.position;
            explosion.SetActive(true);
            CameraShake.instance.ShakeCamera();
            
            other.GetComponent<PlayerInfo>().TakeDamage(damage);
            
            gameObject.SetActive(false);
            

        }

        if (other.CompareTag("Wall"))
        {
            explosion.SetActive(false);

            explosion.transform.position = gameObject.transform.position;
            explosion.SetActive(true);
            CameraShake.instance.ShakeCamera();
            
            gameObject.SetActive(false);

            
        }
    }

   
}
