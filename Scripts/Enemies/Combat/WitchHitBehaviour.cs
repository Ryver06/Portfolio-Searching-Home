using System.Collections;
using UnityEngine;

public class WitchHitBehaviour : MonoBehaviour
{
    private static readonly int Hash_hitDirection = Animator.StringToHash("hitDirection");
    private static readonly int Hash_hitTrigger = Animator.StringToHash("hitTrigger");
    
    
    private Transform victim;
    private Animator animator;
    private WitchBehaviour witchBehaviour;
    private void Awake()
    {
        victim = transform;
        animator = GetComponentInChildren<Animator>();
        witchBehaviour = GetComponent<WitchBehaviour>();
    }
    
    public void Anim_TakeHit(Transform attacker)
    {
        Vector3 dir = attacker.position - victim.position;
        dir.y = 0;
      
        float angle = Vector3.SignedAngle(victim.forward, dir, Vector3.up);

        float hitDirection = 0f;

        if (angle >= -45f && angle <= 45f)
        {
            animator.SetLayerWeight(1, 0.5f);
            StartCoroutine(ResetLayerWeight());
            hitDirection = 0f; //hit from front
        }
        else if (angle >= 45f && angle <= 135f)
        {
            animator.SetLayerWeight(1, 0.5f);
            StartCoroutine(ResetLayerWeight());
            hitDirection = 1f; //hit from right
        }
        else if (angle >= 135f || angle <= -135f)
        {
            animator.SetLayerWeight(1, 0.5f);
            StartCoroutine(ResetLayerWeight());
            hitDirection = 2f; //hit from behind
        }
        else
        {
            animator.SetLayerWeight(1, 0f);
            StartCoroutine(ResetLayerWeight());
            hitDirection = 3f; //hit from left
        }
        
      
        animator.SetFloat(Hash_hitDirection, hitDirection);
        animator.SetTrigger(Hash_hitTrigger);
        witchBehaviour.CheckCanAttack();
    }

    IEnumerator ResetLayerWeight()
    {
        yield return new WaitForSeconds(0.5f);
        animator.SetLayerWeight(0, 1f);
    }
}
