using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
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
    [SerializeField] private int samplesPerPixel;
    [SerializeField] private int frame;
    [SerializeField] private int maxBounce;

    private RenderTexture rtTarget; // The render texture we will write from
    private int kernel;
    private Camera mainCamera;

    private static int renderTexCS = Shader.PropertyToID("Result");

    [StructLayout(LayoutKind.Sequential)]
    private struct SphereData
    {
        public Vector3 position;
        public float radius;
        public RayTraceMaterial material;
    }
    private GraphicsBuffer spheresBuffer;

    void Start()
    {
        if (Camera.main != null)
            mainCamera = Camera.main;
        
        rtTarget = new RenderTexture(screenWidth, screenHeight, 0, RenderTextureFormat.ARGB32)
        {
            enableRandomWrite = true,
            filterMode = FilterMode.Point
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
        frame++;
    }

    void SetShaderParameters()
    {
        // No longer need this, we convert to NDC in shader -> transform to world space
        // Vector3 pixel00 = viewportBottomLeft + 0.5f * (deltaU + deltaV);

        computeShader.SetTexture(kernel, renderTexCS, rtTarget);
        computeShader.SetVector("CameraCenter", mainCamera.transform.position);
        computeShader.SetFloat("Time", Time.time);
        computeShader.SetMatrix("InverseMatrix", mainCamera.projectionMatrix.inverse);
        computeShader.SetMatrix("CameraToWorldMatrix", mainCamera.cameraToWorldMatrix);
        computeShader.SetInt("ScreenWidth", screenWidth);
        computeShader.SetInt("ScreenHeight", screenHeight);
        computeShader.SetInt("SamplesPerPixel", samplesPerPixel);
        computeShader.SetInt("Frame", frame);
        computeShader.SetInt("MaxBounce", maxBounce);
    }

    void CreateSpheres()
    {
        Sphere[] spheres = FindObjectsByType<Sphere>();
        SphereData[] sphereDatas = new SphereData[spheres.Length];
        for (int i = 0; i < spheres.Length; i++)
        {
            sphereDatas[i] =  new SphereData()
            {
                position = spheres[i].center,
                radius = spheres[i].radius,
                material = spheres[i].material
            };
        }
        if (spheresBuffer == null)
        {
            spheresBuffer = new GraphicsBuffer(GraphicsBuffer.Target.Structured, spheres.Length, Marshal.SizeOf(typeof(SphereData)));
        }

        spheresBuffer.SetData(sphereDatas);
        computeShader.SetBuffer(kernel, "Spheres", spheresBuffer);
        computeShader.SetInt("NumSpheres", spheres.Length);
    }

    private void OnDestroy()
    {
        spheresBuffer.Release();
        spheresBuffer = null;
    }
}
