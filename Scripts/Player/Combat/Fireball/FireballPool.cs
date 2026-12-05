using System;
using System.Collections.Generic;
using UnityEngine;

public class FireballPool : MonoBehaviour
{
   public static FireballPool instance;
   public List<GameObject> fireballList = new List<GameObject>();
   private int fireballAmount = 20;
   
   [SerializeField] private GameObject fireballPrefab;
  
   private void Awake()
   {
      instance = this;
   }

   private void Start()
   {
      for (int i = 0; i < fireballAmount; i++)
      {
         GameObject obj = Instantiate(fireballPrefab, transform); 
         obj.SetActive(false);
         fireballList.Add(obj);
         
         //creates all the fireballs in a container and turns them off. they get added to the list of fireballs.
         //this is better for our cpu and improves perfomance.
      }
   }

   /// <summary>
   /// if a fireball is available (turned off) then returns a fireball
   /// </summary>
   /// <returns></returns>
   public GameObject GetFireball()
   {
      for (int i = 0; i < fireballList.Count; i++)
      {
         if (!fireballList[i].activeInHierarchy)
         {
            return fireballList[i];
         }
      }
      return null;
   }

   public void LevelUp_Fireball(int add)
   {
      for (int i = 0; i < fireballList.Count; i++)
      {
         fireballList[i].GetComponent<Fireball>().damage += add;
      }
   }
}
