using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ChangeSkybox : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private GameObject nodeParent;
    private Node[] nodes;
    private Material skybox;
    private Material originalSkybox;

    /// <summary>
    /// Upon start, set original skybox and get all nodes
    /// </summary>
    void Start()
    {
        originalSkybox = RenderSettings.skybox;
        nodes = nodeParent.GetComponentsInChildren<Node>();
    }

    /// <summary>
    /// Load a new skybox and set proper values
    /// </summary>
    public void LoadSkybox()
    {
        Node panorama = GetClosestImage();
        Debug.Log(panorama.GameObject().name);
        Shader shader = Shader.Find("Skybox/Panoramic");
        skybox = new Material(shader);
        skybox.SetTexture("_MainTex", panorama.image);
        skybox.SetFloat("_Exposure", 1f);
        skybox.SetFloat("_Rotation", 0f);
        skybox.SetFloat("_Mapping", 0f);
        skybox.SetFloat("_ImageType", 0f);
        skybox.SetFloat("_Rotation", panorama.rotation);
        RenderSettings.skybox = skybox;
        DynamicGI.UpdateEnvironment();
    }

    /// <summary>
    /// Revert the skybox to its original values
    /// </summary>
    public void RevertSkybox()
    {
        RenderSettings.skybox = originalSkybox;
        DynamicGI.UpdateEnvironment();
        Destroy(skybox);
    }

    /// <summary>
    /// Get the image from the closest node
    /// </summary>
    /// <returns>The image from the closest node</returns>
    private Node GetClosestImage()
    {
        Node closestNode = nodes[0];
        for (int i = 1; i < nodes.Length; i++)
        {
            if (Vector3.Distance(player.position, nodes[i].transform.position) < Vector3.Distance(player.position, closestNode.transform.position))
            {
                closestNode = nodes[i];
            }
        }
        return closestNode;
    }
}
