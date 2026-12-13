using System;
using UnityEngine;

public struct RayTraceMaterial
{
    public Color albedoColor;
    public float specularAmount;

    public void Initialize()
    {
        albedoColor = Color.white;
        specularAmount = 0;
    }
}
