using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class FadeIntro : MonoBehaviour
{
    public Image fadeImage;
    public float duration = 2f;

    void Start()
    {
        StartCoroutine(FadeIn());
    }

    IEnumerator FadeIn()
    {
        float t = 0;

        while (t < duration)
        {
            t += Time.deltaTime;
            float a = 1 - (t / duration);
            fadeImage.color = new Color(0, 0, 0, a);
            yield return null;
        }

        fadeImage.color = new Color(0, 0, 0, 0);
    }
}