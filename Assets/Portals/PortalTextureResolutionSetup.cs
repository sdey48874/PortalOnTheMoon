using UnityEngine;

public class PortalTextureResolutionSetup : MonoBehaviour
{
    [SerializeField] private Camera cameraB;
    [SerializeField] private Material cameraMaterialB;

    void Start()
    {
        if (cameraB.targetTexture != null)
            cameraB.targetTexture.Release();
        cameraB.targetTexture = new RenderTexture(Screen.width, Screen.height, 24);
        cameraMaterialB.mainTexture = cameraB.targetTexture;
    }
}
