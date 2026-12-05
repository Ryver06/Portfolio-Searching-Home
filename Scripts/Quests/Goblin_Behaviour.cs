using System;
using UnityEngine;

public class Goblin_Behaviour : MonoBehaviour
{
    public Transform ork;
    
    private Transform player;
    private bool isNearby;
    private Animator Goblin_anim;
    private void Awake()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        Goblin_anim = GetComponent<Animator>();
    }

    private void Update()
    {
        if (isNearby)
        {
            Goblin_anim.SetBool("isNear", true);
            gameObject.transform.LookAt(player);
            return;
        }
        
        Goblin_anim.SetBool("isNear", false);
        gameObject.transform.LookAt(ork);
    }

    public void SetBool(bool status)
    {
        isNearby = status;
    }
}
