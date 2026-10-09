using UnityEngine;
using UnityEngine.UI;

public class RayTracerBasic : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RawImage rawImage; // We will apply our RT here
    [SerializeField] private ComputeShader rtComputeShader;

    [Header("Settings")]
    [SerializeField] private int screenWidth;
    [SerializeField] private int screenHeight;

    private RenderTexture rtTarget; // The render texture we will write from


    private static int renderTexCS = Shader.PropertyToID("Result");

    void Start()
    {
        var renderTextureDesc = new RenderTextureDescriptor() {
            enableRandomWrite = true,
            width = screenWidth,
            height = screenHeight,
            
        };
        rtTarget = new RenderTexture(renderTextureDesc);
        rtTarget.Create();

        rawImage.texture = rtTarget;
    }

    // Update is called once per frame
    void Update()
    {
        int kernel = rtComputeShader.FindKernel("RayTracerBasic");

        rtComputeShader.SetTexture(kernel, renderTexCS, rtTarget);
        rtComputeShader.Dispatch(kernel, screenWidth / 8, screenHeight / 8, 1);
    }
}
