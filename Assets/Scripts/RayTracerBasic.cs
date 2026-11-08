using UnityEngine;
using UnityEngine.UI;

public class RayTracerBasic : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RawImage rawImage; // We will apply our RT here
    [SerializeField] private ComputeShader computeShader;

    [Header("Settings")]
    [SerializeField] private int screenWidth;
    [SerializeField] private int screenHeight;

    private RenderTexture rtTarget; // The render texture we will write from
    private int kernel;
    private Camera mainCamera;

    private static int renderTexCS = Shader.PropertyToID("Result");

    void Start()
    {
        if (Camera.main != null)
            mainCamera = Camera.main;
        
        rtTarget = new RenderTexture(screenWidth, screenHeight, 0, RenderTextureFormat.ARGB32)
        {
            enableRandomWrite = true,
        };
        rtTarget.Create();
        
        kernel = computeShader.FindKernel("RayTracingBasic");
        
        SetShaderParameters();
        
        rawImage.texture = rtTarget;
    }

    // Update is called once per frame
    void Update()
    {
        SetShaderParameters();
        computeShader.SetFloat("Time", Time.time);
        computeShader.Dispatch(kernel, screenWidth / 8, screenHeight / 8, 1);
    }

    void SetShaderParameters()
    {
        float focalLength = Camera.FieldOfViewToFocalLength(mainCamera.fieldOfView, 24f);
        
        // Converting raw resolution to a virtual viewport with smaller size.
        Vector3 viewportV = new Vector3(0, 2.0f, 0);
        Vector3 viewportU = new Vector3(2.0f * (1920.0f / 1080), 0, 0);
        Vector3 deltaU = viewportU / screenWidth;
        Vector3 deltaV = viewportV / screenHeight;
        Vector3 viewportBottomLeft =
            mainCamera.transform.position - new Vector3(0, 0, 1) - viewportU / 2 - viewportV / 2;
        Vector3 pixel00 = viewportBottomLeft + 0.5f * (deltaU + deltaV);
        
        computeShader.SetTexture(kernel, renderTexCS, rtTarget);
        computeShader.SetVector("CameraCenter", mainCamera.transform.position);
        computeShader.SetVector("Pixel00Loc", pixel00);
        computeShader.SetVector("DeltaU", deltaU);
        computeShader.SetVector("DeltaV", deltaV);
    }
}
