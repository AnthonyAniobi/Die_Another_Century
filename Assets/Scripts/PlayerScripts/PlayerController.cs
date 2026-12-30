using UnityEngine;

public class PlayerController : NpcController
{
    public bool isPlayerDead = false;
    private float DieDelay = 3f;

    public bool canControlPlayer = true; // Flag to control player input

    public void Initialize(
        float dieDelay = 3f
    )
    {
        DieDelay = dieDelay;
        mapIcon.SetActive(true);
    }
    private void Update()
    {
        if(isPlayerDead)
        {
            return;
        }
        if (!canControlPlayer)
        {
            return;
        }
        move = CustomInput.Instance.move;
        look = CustomInput.Instance.look;
        sprinting = CustomInput.Instance.sprint;
        jump = CustomInput.Instance.jump;
    }

    public override void SetPlayerTransform(Transform player)
    {
    }

    public override void NpcDies()
    {
        isPlayerDead = true;
        animator.SetTrigger("Die");
        RemoveNpcAfterDeath(DieDelay);
    }
}
