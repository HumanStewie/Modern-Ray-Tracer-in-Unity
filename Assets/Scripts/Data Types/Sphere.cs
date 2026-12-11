using UnityEngine;

public class Sphere : MonoBehaviour
{
    [HideInInspector]
    public float radius;
    [HideInInspector]
    public Vector3 center;

    void Start()
    {
        center = transform.position;
        radius = transform.localScale.x * 0.5f;
    }
}
