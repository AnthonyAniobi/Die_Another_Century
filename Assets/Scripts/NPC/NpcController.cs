using UnityEngine;

public abstract class NpcController : MonoBehaviour
{
    internal Vector2 move = Vector2.zero;
    internal bool sprinting = false;

    public abstract void SetPlayerTransform(Transform player);
}
