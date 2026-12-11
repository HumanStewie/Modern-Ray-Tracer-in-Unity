using System;
using System.Collections.Generic;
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

    private GraphicsBuffer graphicsBuffer;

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
        CreateSpheres();
        computeShader.Dispatch(kernel, screenWidth / 8, screenHeight / 8, 1);
    }

    void SetShaderParameters()
    {
        float focalLength = Camera.FieldOfViewToFocalLength(mainCamera.fieldOfView, 24f);
        
        // No longer need this, we convert to NDC in shader -> transform to world space
        // Vector3 pixel00 = viewportBottomLeft + 0.5f * (deltaU + deltaV);

        computeShader.SetTexture(kernel, renderTexCS, rtTarget);
        computeShader.SetVector("CameraCenter", mainCamera.transform.position);
        computeShader.SetFloat("Time", Time.time);
        computeShader.SetMatrix("InverseMatrix", mainCamera.projectionMatrix.inverse);
        computeShader.SetMatrix("CameraToWorldMatrix", mainCamera.cameraToWorldMatrix);
        computeShader.SetInt("ScreenWidth", screenWidth);
        computeShader.SetInt("ScreenHeight", screenHeight);
    }

    void CreateSpheres()
    {
        Sphere[] spheres = FindObjectsByType<Sphere>();        
        
    }
}
