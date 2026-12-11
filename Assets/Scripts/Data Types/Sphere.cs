using UnityEngine;

public class Sphere : MonoBehaviour
{
    public float radius;
    public Vector3 center;

    void Start()
    {
        center = transform.position;
        radius = transform.localScale.x * 0.5f;
    }
}
