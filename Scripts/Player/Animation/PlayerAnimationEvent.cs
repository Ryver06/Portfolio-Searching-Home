using UnityEngine;

public class PlayerAnimationEvent : MonoBehaviour
{
    [SerializeField] private GameObject damageCollider;
    [SerializeField] private PlayerInfo playerInfo;

    public void ShakeCamEvent()
    {
        CameraShake.instance.ShakeCamera();
    }
    
    public void TurnColliderOn()
    {
        damageCollider.SetActive(true);
    }
    
    public void TurnColliderOff()
    {
        damageCollider.SetActive(false);
    }
    
    public void InvulnerableOn()
    {
        playerInfo.IsInvulnerable();
    }
    
    public void InvulnerableOff()
    {
        playerInfo.IsNotInvulnerable();
    }

    public void EnableInput()
    {
        PlayerController.Instance.EnableInput();
    }
    
    public void DisableInput()
    {
        PlayerController.Instance.DisableInput();
    }
}
