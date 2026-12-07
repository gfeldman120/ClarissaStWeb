using UnityEngine;

public class SFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sfx;

    public void PlaySFX()
    {
        audioSource.PlayOneShot(sfx);
    }
}
