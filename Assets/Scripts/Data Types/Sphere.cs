using UnityEngine;

public class Sphere : MonoBehaviour
{
    [HideInInspector]
    public float radius;
    [HideInInspector]
    public Vector3 center;
    public RayTraceMaterial material;

    void Start()
    {
        center = transform.position;
        radius = transform.localScale.x * 0.5f;
        material = new RayTraceMaterial();
        material.Initialize();
    }
}
