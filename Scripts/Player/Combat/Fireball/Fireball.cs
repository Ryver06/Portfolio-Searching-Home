using System;
using System.Collections;
using UnityEngine;

public class Fireball : MonoBehaviour
{
 private Rigidbody _rb;
 [SerializeField] private float speed = 20f;
 public int damage;

 private void Awake()
 {
    _rb = GetComponent<Rigidbody>();
 }

 
 //the fireballs get shot in a specific direction with the set speed
 public void Shooting(Vector3 direction)
 {
    if (gameObject.activeSelf)
    {
       _rb.linearVelocity = Vector3.zero;
       _rb.angularVelocity = Vector3.zero;
       _rb.linearVelocity = direction.normalized * speed;
       
       StartCoroutine(StopFireball());
    }
 }

 
 //after 3 seconds, the fireball gets turned off, so that it doesn't fly endlessly
 private IEnumerator StopFireball()
 {
    yield return new WaitForSeconds(3f);
    gameObject.SetActive(false);
    _rb.linearVelocity = Vector3.zero;
 }

 
 private void OnTriggerEnter(Collider other)
 {
    switch (other.tag)
    {
       case "Wall":
          gameObject.SetActive(false);
          _rb.linearVelocity = Vector3.zero;
          break;
       
       case "Enemy":
          other.gameObject.GetComponent<EnemyHealth>().TakeDamage(damage);
          other.GetComponent<HitBehaviour>().Anim_TakeHit(gameObject.transform);
          gameObject.SetActive(false);
          _rb.linearVelocity = Vector3.zero;
          break;
       
       case "Witch":
          other.GetComponent<WitchHealth>().TakeDamage(damage);
          other.GetComponent<WitchHitBehaviour>().Anim_TakeHit(gameObject.transform);
          gameObject.SetActive(false);
          _rb.linearVelocity = Vector3.zero;
          break;
       
       case "Boss":
          other.gameObject.GetComponent<BossHealth>().TakeDamage(damage);
          other.GetComponent<Boss_HitBehaviour>().Anim_TakeHit(gameObject.transform);
          gameObject.SetActive(false);
          _rb.linearVelocity = Vector3.zero;
          break;
    }
    
    

   
    
    
 }
 
}
