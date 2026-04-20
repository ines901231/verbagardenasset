using UnityEngine;

public class NPCIndicator : MonoBehaviour
{
    public Transform npc;
    public Transform player;

    public GameObject arrowBig;
    public RectTransform arrowSmall;
    public bool isCompleted = false;

    void Update()
    {
        if (isCompleted)
        {
            arrowBig.SetActive(false);
            arrowSmall.gameObject.SetActive(false);
            return;
        }

        Vector3 screenPos = Camera.main.WorldToScreenPoint(npc.position);

        bool isVisible = screenPos.z > 0 &&
                         screenPos.x > 0 && screenPos.x < Screen.width &&
                         screenPos.y > 0 && screenPos.y < Screen.height;

        if (isVisible)
        {
            arrowBig.SetActive(true);
            arrowSmall.gameObject.SetActive(false);
        }
        else
        {
            arrowBig.SetActive(false);
            arrowSmall.gameObject.SetActive(true);

            if (screenPos.z < 0)
            {
                screenPos *= -1;
            }

            Vector3 clamped = screenPos;
            clamped.x = Mathf.Clamp(clamped.x, 50, Screen.width - 50);
            clamped.y = Mathf.Clamp(clamped.y, 50, Screen.height - 50);

            arrowSmall.position = clamped;

            Vector3 dir = (npc.position - player.position).normalized;
            float angle = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
            arrowSmall.rotation = Quaternion.Euler(0, 0, -angle);
        }
    }
}