using System;
using System.Collections;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Serialization;
using Random = UnityEngine.Random;

public class Enemy_AnimationEvents : MonoBehaviour
{
   #region Inspector
   
   [Header("Forest Guardian")]
   [SerializeField] private Collider weaponColldier;

   [Header("Forest Witch")] 
   [SerializeField] private WitchBehaviour witchBehaviour;
   [SerializeField] private WitchHealth witchHealth;
   
   [Header("Fireball")]
   [SerializeField] private float fireballForce;
   [SerializeField] private GameObject fireballPrefab;
   [SerializeField] private GameObject handFireball;
   [SerializeField] private Transform fireballPos;
   [SerializeField] private Rigidbody fireball_rb;
   [SerializeField] private Transform player;

   [Header("Healing")] 
   [SerializeField] private GameObject effect;
   [SerializeField] private GameObject sparkles;
   
   [Header("Fire Rain")]
   [SerializeField] private int summonAmount = 5;
   [SerializeField] private GameObject fireballVFXPrefab;
   [SerializeField] private GameObject dangerzonePrefab;
   [SerializeField] private GameObject TriggerPrefab;
   [SerializeField] private float maxRadius = 5f;
   [SerializeField] private float minRadius;
    
   [SerializeField] private LayerMask groundLayer;
   [SerializeField] private float rayHeight = 20f;
   
   [SerializeField] private List<GameObject> dangerList = new List<GameObject>();
   [SerializeField] private List<GameObject> triggerList = new List<GameObject>();
   [SerializeField]private List<GameObject> VFXList = new List<GameObject>();

   #endregion

   private void Awake()
   {

      //only spawns the objects if the enemy is a witch
      if (gameObject.tag == "Witch")
      {
         
      for (int i = 0; i < summonAmount; i++)
      {
         dangerList.Add(Instantiate(dangerzonePrefab)); //prefabs get spawned into the list
         triggerList.Add(Instantiate(TriggerPrefab));
         VFXList.Add(Instantiate(fireballVFXPrefab));
      }

      foreach (GameObject obj in dangerList)
      {
         obj.SetActive(false); //all objects in the list get turned off
      }
       
      foreach (GameObject obj in triggerList)
      {
         obj.SetActive(false);
      }
       
      foreach (GameObject obj in VFXList)
      {
         obj.SetActive(false);
      }
      
      }
   }

   private void Update()
   {
      fireballPos.LookAt(player);
   }

   #region Collider
   
   public void ColliderOn()
   {
      weaponColldier.enabled = true;
   }
   
   public void ColliderOff()
   {
      weaponColldier.enabled = false;
   }
   
   #endregion

   #region Fireball
   
   public void FireballAttack()
   {
      witchBehaviour.InView();
      handFireball.SetActive(true);


      StartCoroutine(Fireball());
   }

   IEnumerator Fireball()
   {
      yield return new WaitForSeconds(2.25f);
      
      fireballPrefab.transform.position = fireballPos.position;
      
      yield return new WaitForSeconds(0.5f);

      
      fireballPrefab.SetActive(true);
      fireball_rb.linearVelocity = fireballPos.forward * fireballForce;
      handFireball.SetActive(false);
      
      yield return new WaitForSeconds(2f);
      
      fireballPrefab.SetActive(false);
      fireball_rb.linearVelocity = new Vector3(0, 0, 0);

   }
   
   #endregion

   #region Heal
   
   public void HealCast()
   {
      StartCoroutine(Healing());
   }

   IEnumerator Healing()
   {
      effect.SetActive(true);
      yield return new WaitForSeconds(3f);
      
      
      effect.SetActive(false);
      sparkles.SetActive(true);
      witchHealth.Healing(25);

      yield return new WaitForSeconds(1f);
      
      sparkles.SetActive(false);
   }
   #endregion

   #region Fire Rain

   public void CastFireRain()
   {
      for (int i = 0; i < dangerList.Count; i++)
      {
         int listCount = i; //keeps track on what part of the list we're on
            
         //grabs a random spot on a 2d circle
         Vector2 randomCircle = Random.insideUnitCircle.normalized * Random.Range(minRadius, maxRadius); 
            
         Vector3 randomOffset = new Vector3(randomCircle.x, 0f, randomCircle.y);
         Vector3 rayStart = transform.position + randomOffset + Vector3.up * rayHeight;

         Vector3 spawnposition = transform.position + randomOffset;

         if (Physics.Raycast(rayStart, Vector3.down, out RaycastHit hit, 100f, groundLayer))
         {
            spawnposition = hit.point;
         }
         
         //sets the spawn position into 3d space               
         //Vector3 spawnposition = transform.position + new Vector3(randomCircle.x,  gameObject.transform.position.y -1f, randomCircle.y);

            
         //sets the decals to the position and turns them on
         dangerList[i].transform.position = new Vector3(spawnposition.x, spawnposition.y - 0.5f, spawnposition.z);
         dangerList[i].SetActive(true);
            
         //sets the trigger to the position but doesn't turn them on yet
         triggerList[i].transform.position = spawnposition;
            
         StartCoroutine(SpawnFireBall(spawnposition, listCount));
          
      }
   }

   IEnumerator SpawnFireBall(Vector3 position, int listCount)
   {
      handFireball.SetActive(true);
        
      yield return new WaitForSeconds(3);
      
      handFireball.SetActive(false);
       
      foreach (GameObject danger in dangerList)
      {
         danger.SetActive(false);
      }

      VFXList[listCount].transform.position = new Vector3(position.x, position.y + 6f, position.z);
      VFXList[listCount].transform.rotation = Quaternion.Euler(90, 0, 0);
      VFXList[listCount].SetActive(true);
        
        
      yield return new WaitForSeconds(0.5f);
        
      foreach (GameObject trigger in triggerList)
      {
         trigger.SetActive(true);
      }
        
      yield return new WaitForSeconds(1f);
        
      foreach (GameObject trigger in triggerList)
      {
         trigger.SetActive(false);
      }
      foreach (GameObject VFX in VFXList)
      {
         VFX.SetActive(false);
      }
   }


  #endregion

  #region death

  public void AfterDeath()
  {
     StopAllCoroutines();

     if (gameObject.tag == "Witch")
     {
        //turn everything off
        
        foreach (GameObject obj in dangerList)
        {
           obj.SetActive(false); 
        }
       
        foreach (GameObject obj in triggerList)
        {
           obj.SetActive(false);
        }
       
        foreach (GameObject obj in VFXList)
        {
           obj.SetActive(false);
        }
        
        handFireball.SetActive(false);
        
        sparkles.SetActive(false);
     }

     if (gameObject.tag == "Enemy")
     {
        weaponColldier.enabled = false;
     }
  }

  #endregion
}
