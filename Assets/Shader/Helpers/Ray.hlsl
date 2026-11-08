struct Ray {
    float3 origin;
    float3 direction;
    float3 at(float t)
    {
        return origin + direction * t;
    }
};

