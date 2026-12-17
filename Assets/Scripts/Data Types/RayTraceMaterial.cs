using System;
using UnityEngine;

[Serializable]
public struct RayTraceMaterial
{
    public Color albedoColor;
    public float smoothness;
    public float specProbability;
    public float roughness;
    public float IOR;
}
