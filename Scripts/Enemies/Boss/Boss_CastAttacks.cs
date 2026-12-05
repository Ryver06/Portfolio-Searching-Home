using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Boss_CastAttacks : MonoBehaviour
{
   [Header("Hand Swoosh")] 
   [SerializeField] private GameObject DamageCollider;
   
   [Header("Rock Throwing")]
   [SerializeField] private float rockForce;
   [SerializeField] private GameObject rockObject;
   [SerializeField] private GameObject handRock;
   [SerializeField] private Transform rockPos;
   [SerializeField] private Rigidbody rock_rb;
   [SerializeField] private Transform player;

   [Header("Shard Attack")]
   [SerializeField] private GameObject[] shardVFXPrefab;
   [SerializeField] private GameObject dangerPlusIndicator;
   [SerializeField] private TargetPlayer targetPlayer;
   
   
  
   private void Update()
   {
      rockPos.LookAt(player);
   }
   

   #region Rock Throwing
   
   public void RockAttack()
   {
      
      handRock.SetActive(true);


      StartCoroutine(ThrowingRock());
   }

   IEnumerator ThrowingRock()
   {
      yield return new WaitForSeconds(4f);
      
      rockObject.transform.position = rockPos.position;
      
      rockObject.SetActive(true);
      rock_rb.linearVelocity = rockPos.forward * rockForce;
      handRock.SetActive(false);
      
      yield return new WaitForSeconds(2f);
      
      rockObject.SetActive(false);
      rock_rb.linearVelocity = new Vector3(0, 0, 0);

   }
   
   #endregion
   
   #region Collider
   
   public void ColliderOn()
   {
      DamageCollider.SetActive(true);
   }
   
   public void ColliderOff()
   {
      DamageCollider.SetActive(false);
   }
   
   #endregion
   
   #region ShardAttack

    

 
      public void ShardAttack()
      {
        StartCoroutine(SpawnShardAttack());
       }

       IEnumerator SpawnShardAttack()
      {
      
        
         //activate indicator
         dangerPlusIndicator.SetActive(true);
         targetPlayer.TrackPlayer();
         yield return new WaitForSeconds(4.5f);
        
         //turn indicator off
         dangerPlusIndicator.SetActive(false);
         CameraShake.instance.ShakeCamera();
         
        
         foreach (GameObject shard in shardVFXPrefab)
         {
            shard.SetActive(true);
         }
        
         yield return new WaitForSeconds(2f);
        
         foreach (GameObject shard in shardVFXPrefab)
         {
            shard.SetActive(false);
         }
        
      }
       
       
    
     #endregion

     public void AfterDeath()
     {
        StopAllCoroutines();
        
        handRock.SetActive(false);
        DamageCollider.SetActive(false);
     }
     
     public void Footstep()
     {
        CameraShake.instance.ShakeCamera_Boss();
     }
}
