using UnityEngine;

public class ArrowBounce : MonoBehaviour
{
    public float speed = 2f;
    public float height = 0.1f;

    private Vector3 startPos;

    void Start()
    {
        startPos = transform.localPosition;
    }

    void Update()
    {
        float y = Mathf.Sin(Time.time * speed) * height;
        transform.localPosition = startPos + new Vector3(0, y, 0);
        transform.forward = Camera.main.transform.forward;
    }
}