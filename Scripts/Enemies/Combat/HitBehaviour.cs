using System;
using System.Collections;
using UnityEngine;

public class HitBehaviour : MonoBehaviour
{
   
   private static readonly int Hash_hitDirection = Animator.StringToHash("hitDirection");
   private static readonly int Hash_hitTrigger = Animator.StringToHash("hitTrigger");
   private static readonly int Hash_isBlocked = Animator.StringToHash("isBlocked");
   
   private Animator animator;
   private Transform victim;

   private int hitCount;
   private bool isBlocked;

   private void Awake()
   {
      victim = transform;
      animator = GetComponentInChildren<Animator>();
   }

   private void Update()
   {
      animator.SetBool(Hash_isBlocked, isBlocked);
      HitCountUpdate();
   }

   public void Anim_TakeHit(Transform attacker)
   {
      Vector3 dir = attacker.position - victim.position;
      dir.y = 0;
      
      float angle = Vector3.SignedAngle(victim.forward, dir, Vector3.up);

      float hitDirection = 0f;

      if (angle >= -45f && angle <= 45f)
      {
         hitDirection = 0f; //hit from front
      }
      else if (angle >= 45f && angle <= 135f)
      {
         hitDirection = 1f; //hit from right
      }
      else if (angle >= 135f || angle <= -135f)
      {
         hitDirection = 2f; //hit from behind
      }
      else
      {
         hitDirection = 3f; //hit from left
      }

      hitCount += 1;
      
      animator.SetFloat(Hash_hitDirection, hitDirection);
      animator.SetTrigger(Hash_hitTrigger);
   }

   private void HitCountUpdate()
   {
      if (hitCount == 3)
      {
         isBlocked = true;
         StartCoroutine(Unblock());
      }
   }

   IEnumerator Unblock()
   {
      yield return new WaitForSeconds(4f);
      isBlocked = false;
      hitCount = 0;
   }
}
