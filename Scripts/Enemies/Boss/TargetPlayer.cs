using System;
using System.Collections;
using UnityEngine;

public class TargetPlayer : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private float damping;
    private bool isStopped;
    private void Update()
    {
        
        if (isStopped) return;

        var lookPos = player.transform.position - transform.position;
        lookPos.y = 0;
        var rotation = Quaternion.LookRotation(lookPos);
        transform.rotation = Quaternion.Slerp(transform.rotation, rotation, Time.deltaTime * damping);


        //transform.LookAt(player.transform, Vector3.up);
    }

    public void TrackPlayer()
    {
        StartCoroutine(Stopping());
    }
    
    IEnumerator Stopping()
    {
        isStopped = false;
        yield return new WaitForSeconds(3.5f);
        isStopped = true;
    }
}
