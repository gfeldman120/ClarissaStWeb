using UnityEngine;

public class FakeGif : MonoBehaviour
{
    // Gif-related editable values
    [SerializeField] private Texture2D[] frames;
    [SerializeField] private Material material;
    [SerializeField] private float framesPerSecond = 12f;
    [SerializeField] private bool loop = true;
    // Player info
    [SerializeField] private bool facePlayer = true;
    [SerializeField] private bool ignorePitch = true;
    [SerializeField] private Transform playerTransform;

    private int currentFrame;
    private float timer;

    /// <summary>
    /// On enable, make sure nothing is missing
    /// </summary>
    void OnEnable()
    {
        // If something is missing, don't play
        if (frames == null || frames.Length == 0 || material == null || (facePlayer && playerTransform == null))
        {
            Debug.LogError("FakeGif missing values");
            enabled = false;
            return;
        }
        // Set first frame
        material.mainTexture = frames[0];
    }

    /// <summary>
    /// On every frame, check to see if the frame needs to be updated
    /// </summary>
    void Update()
    {
        // Face player if needed
        if (facePlayer)
        {
            Vector3 direction = (playerTransform.position - transform.position).normalized;
            if (ignorePitch)
            {
                direction.y = 0;
                direction.Normalize();
            }
            // Don't set direction if magnitude is 0
            if (direction.magnitude > 0f)
            {
                transform.forward = direction;
                transform.Rotate(new Vector3(90, 0, 0));
            }
        }
        // Add time to timer, see if a frame has passed
        timer += Time.deltaTime;
        if (timer >= 1f / framesPerSecond)
        {
            // Frame passed, reduce timer by frame time and move frame forward
            timer -= 1f / framesPerSecond;
            currentFrame++;
            if (currentFrame >= frames.Length)
            {
                // If not looping, stop here
                if (loop)
                    currentFrame = 0;
                else
                {
                    currentFrame = frames.Length - 1;
                    enabled = false;
                    return;
                }
            }
            // Update the material
            material.mainTexture = frames[currentFrame];
        }
    }
}