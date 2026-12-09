using UnityEngine;
using System.Collections;

public class SFX : MonoBehaviour
{
    public AudioSource audioSource;
    public AudioClip sfx;
    public float pushDistance = 0.08f;
    public float pushSpeed = 0.6f;
    private Vector3 basePosition;

    void Start()
    {
        basePosition = transform.position;
    }

    /// <summary>
    /// Play the audio and play the visual
    /// </summary>
    public void PlaySFX()
    {
        audioSource.Stop();
        audioSource.PlayOneShot(sfx);
        StartCoroutine(VisualPush());
    }

    /// <summary>
    /// Push the button back and forward
    /// </summary>
    IEnumerator VisualPush()
    {
        float distance = 0.0f;
        while (distance <= pushDistance)
        {
            yield return null;
            distance += Time.deltaTime * pushSpeed;
            transform.position = basePosition + transform.forward * distance;
        }
        distance = pushDistance;
        while (distance >= 0.0f)
        {
            yield return null;
            distance -= Time.deltaTime * pushSpeed;
            transform.position = basePosition + transform.forward * distance;
        }
        distance = 0.0f;
    }
}
