struct Material
{
    float4 albedo;
    float smoothness;
    float specProbability;
    float roughness;
    float IOR;
}; 

struct Sphere {
    float3 center;
    float radius;
    Material material;
};

struct Triangle {
    float3 p0;
    float3 p1;
    float3 p2;
    
};

struct HitRecord {
    float3 position;
    float3 normal;
    float t;
    Material material;
    bool frontFace;
    bool didHit;
    void setNormal(Ray ray, float3 outwardNormal) {
        frontFace = dot(ray.direction, outwardNormal) < 0;
        normal = frontFace ? outwardNormal : -outwardNormal;
    }
};

