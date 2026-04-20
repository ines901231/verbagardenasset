using UnityEngine;

public class CameraController : MonoBehaviour
{
    public Transform zoomTarget;
    public float zoomSpeed = 5f;

    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private bool isZooming = false;
    public CamFollow camFollow;

    void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
    }

    void Update()
    {
        if (isZooming)
        {
            transform.position = Vector3.Lerp(transform.position, zoomTarget.position, Time.deltaTime * zoomSpeed);
            transform.rotation = Quaternion.Lerp(transform.rotation, zoomTarget.rotation, Time.deltaTime * zoomSpeed);
        }
    }

    public void ZoomIn()
    {
        if (camFollow != null)
            camFollow.isFollowing = false; 

        isZooming = true;
    }

    public void ResetCamera()
    {
        isZooming = false;

        transform.position = originalPosition;
        transform.rotation = originalRotation;

        if (camFollow != null)
            camFollow.isFollowing = true;
    }
}