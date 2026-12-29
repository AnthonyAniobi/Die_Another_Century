using UnityEngine;

public class Forest_World : MonoBehaviour
{
    public GameObject cattleFence;
    public GameObject chickenFence;
    public GameObject farmFence;
    public GameObject rabbitFence;
    public GameObject woodTownFence;
    public GameObject brickTownFence;
    public GameObject windmillPlain;
    public GameObject windmillHill;
    public GameObject cave;
    public Terrain terrain;
    
    public Vector3[] getFenceBorder(GameObject parentFence)
    {
        // get all the fence children in the parent fence
        Transform[] fenceChildren = parentFence.GetComponentsInChildren<Transform>();
        Vector3[] fenceBorder = new Vector3[4];
        // Initialize the border with the first fence's position
        fenceBorder[0] = fenceChildren[0].position;
        fenceBorder[1] = fenceChildren[0].position;
        fenceBorder[2] = fenceChildren[0].position;
        fenceBorder[3] = fenceChildren[0].position;
        // Loop through each fence child to find the outermost positions
        int index = 0;
        foreach (Transform fence in fenceChildren)
        {
            // get the global position of each fence and take the coordinates of the outermost 
            // fences to create a four part border
            if (fence.position.x < fenceBorder[0].x)
            {
                fenceBorder[0] = fence.position;
            }
            if (fence.position.x > fenceBorder[1].x)
            {
                fenceBorder[1] = fence.position;
            }
            if (fence.position.z < fenceBorder[2].z)
            {
                fenceBorder[2] = fence.position;
            }
            if (fence.position.z > fenceBorder[3].z)
            {
                fenceBorder[3] = fence.position;
            }
        }
        return fenceBorder;
    }

    
}
