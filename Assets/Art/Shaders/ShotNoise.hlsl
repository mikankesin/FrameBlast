// 弾の見た目（FireOrb・WaterOrb・ThunderBolt・IceCrystal）で共通の、むらの計算
#ifndef FRAMEBLAST_SHOT_NOISE
#define FRAMEBLAST_SHOT_NOISE

float Hash(float3 p)
{
    p = frac(p * 0.3183099 + 0.1);
    p *= 17.0;
    return frac(p.x * p.y * p.z * (p.x + p.y + p.z));
}

// 0〜1 の、なめらかなむら
float Noise(float3 p)
{
    float3 cell = floor(p);
    float3 f = frac(p);
    f = f * f * (3.0 - 2.0 * f);
    return lerp(
        lerp(lerp(Hash(cell), Hash(cell + float3(1, 0, 0)), f.x),
             lerp(Hash(cell + float3(0, 1, 0)), Hash(cell + float3(1, 1, 0)), f.x), f.y),
        lerp(lerp(Hash(cell + float3(0, 0, 1)), Hash(cell + float3(1, 0, 1)), f.x),
             lerp(Hash(cell + float3(0, 1, 1)), Hash(cell + float3(1, 1, 1)), f.x), f.y), f.z);
}

// 弾ごとに違う数（0〜20）。並んで飛んでも同じ形にならないようにする
float ShotSeed()
{
    return frac(dot(GetObjectToWorldMatrix()._m00_m10_m20, float3(3.1, 5.7, 2.3))) * 20.0;
}

#endif
