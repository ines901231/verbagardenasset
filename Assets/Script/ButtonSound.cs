using UnityEngine;

public class ButtonSound : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip clickSound;
    public AudioClip clackSound;
    public AudioClip vanishSound;
    public AudioClip correctSound;
    public AudioClip wrongSound;
    public AudioClip resultSound;

    public void PlayClick()
    {
        audioSource.PlayOneShot(clickSound);
    }

    public void PlayClack()
    {
        audioSource.PlayOneShot(clackSound);
    }

    public void PlayVanish()
    {
        audioSource.PlayOneShot(vanishSound);
    }

    public void PlayCorrect()
    {
        audioSource.PlayOneShot(correctSound);
    }

    public void PlayWrong()
    {
        audioSource.PlayOneShot(wrongSound);
    }

    public void PlayResult()
    {
        audioSource.PlayOneShot(resultSound);
    }
}