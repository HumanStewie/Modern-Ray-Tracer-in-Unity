// --- RNG Stuff --- Credits to SebLague https://github.com/SebLague/Ray-Tracing/blob/Episode01/Assets/Scripts/Shaders/RayTracing.shader#L189
static const float PI = 3.1415;

// PCG (permuted congruential generator). Thanks to:
// www.pcg-random.org and www.shadertoy.com/view/XlGcRh
uint NextRandom(inout uint state)
{
    state = state * 747796405 + 2891336453;
    uint result = ((state >> ((state >> 28) + 4)) ^ state) * 277803737;
    result = (result >> 22) ^ result;
    return result;
}

float RandomValue(inout uint state) // between [0, 1)
{
    return NextRandom(state) / 4294967295.0; // 2^32 - 1
}

// Random value in normal distribution (with mean=0 and sd=1)
float RandomValueNormalDistribution(inout uint state)
{
    // Thanks to https://stackoverflow.com/a/6178290
    float theta = 2 * PI * RandomValue(state);
    float rho = sqrt(-2 * log(RandomValue(state)));
    return rho * cos(theta);
}

// Reject sampling
float3 RandomVector(inout uint state, float min, float max)
{
    float range = max - min;
    return float3(min + RandomValue(state) * range, min + RandomValue(state) * range, min + RandomValue(state) * range);
}

// Gaussian Distribution - Guarantee map x,y,z to N[0, 1) (maps in the unit sphere)
float3 RandomUnitGaussianVectorHemisphere(inout uint state, float3 normal)
{
    float3 random = normalize(float3(RandomValueNormalDistribution(state), RandomValueNormalDistribution(state), RandomValueNormalDistribution(state)));
    if (dot(random, normal) <= 0) // ensure bounce vector is purely upper hemisphere
        random = -random;
    return random;
}

// Get vector on unit sphere
float3 RandomUnitGaussianVector(inout uint state)
{
    float3 random = normalize(float3(RandomValueNormalDistribution(state), RandomValueNormalDistribution(state), RandomValueNormalDistribution(state)));
    return random;
}