using UnityEngine;

public class PlayerController : NpcController
{
    private void Update()
    {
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
    }
}
