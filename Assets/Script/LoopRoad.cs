using UnityEngine;

public class LoopRoad : MonoBehaviour
{
    public float length = 20f;
    public Transform reference;

    void Update()
    {
        if (transform.position.x < reference.position.x - length)
        {
            transform.position += new Vector3(length * 2, 0, 0);
        }
    }
}