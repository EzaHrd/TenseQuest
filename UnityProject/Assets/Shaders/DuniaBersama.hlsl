#ifndef TQ_DUNIA_BERSAMA
#define TQ_DUNIA_BERSAMA
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"

// Nilai global yang diatur CahayaDunia setiap frame.
float4 _TQ_Pemain;      // xyz = dada pemain, w = 1 bila lubang pandang aktif
float4 _TQ_Angin;       // xy = arah, z = kekuatan, w = waktu
float _TQ_Malam;        // 0 siang, 1 malam
float4 _TQ_Zona[4];     // xz = pusat zona misi, y = jari-jari, w = 1 rusak .. 0 pulih
float4 _TQ_WarnaRusak;
float4 _TQ_AmbienAtas, _TQ_AmbienBawah;
float4 _TQ_LangitAtas, _TQ_LangitUfuk; // warna langit saat ini, dipakai pantulan air
float4 _TQ_AwanSet;     // x = skala, y = laju, z = kuat bayangan awan (0 = mati)
TEXTURE2D(_TQ_AwanTex);

// Bayangan awan yang melintas di tanah, bangunan, dan tokoh.
half BayangAwan(float3 ws)
{
    if (_TQ_AwanSet.z < 0.01) return 1;
    half n = SAMPLE_TEXTURE2D_LOD(_TQ_AwanTex, sampler_LinearRepeat, ws.xz * _TQ_AwanSet.x + _TQ_Angin.xy * (_TQ_Angin.w * _TQ_AwanSet.y), 1).b;
    return 1 - _TQ_AwanSet.z * smoothstep(0.50, 0.66, n);
}

// Hembusan yang berjalan searah angin, 0..1. Rumus yang sama dipakai kain (CahayaDunia.Hembusan).
float HembusTQ(float2 xz)
{
    float h = 0.5 + 0.5 * sin(dot(xz, _TQ_Angin.xy) * 0.11 - _TQ_Angin.w * 0.85);
    return h * h * h * h;
}

float DitherTQ(float2 px)
{
    const float4x4 b = float4x4(0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5) / 16.0;
    uint2 i = uint2(px) % 4;
    return b[i.x][i.y] + 0.03;
}

// Benda di antara kamera dan pemain dilubangi supaya pemain selalu terlihat.
// Yang lebih rendah dari lutut pemain tidak ikut dilubangi, supaya jalan dan lantai tetap utuh.
void LubangPandang(float4 positionCS, float wsY, float tembus)
{
    if (tembus < 0.5 || _TQ_Pemain.w < 0.5) return;
    float jauh = LinearEyeDepth(positionCS.z, _ZBufferParams);
    clip(smoothstep(1.1, 2.8, jauh) - DitherTQ(positionCS.xy)); // dedaunan yang menempel di lensa memudar
    float4 p = TransformWorldToHClip(_TQ_Pemain.xyz);
    float2 uvP = p.xy / p.w * 0.5 + 0.5;
    #if UNITY_UV_STARTS_AT_TOP
    uvP.y = 1.0 - uvP.y;
    #endif
    float2 d = positionCS.xy / _ScaledScreenParams.xy - uvP;
    d.x *= _ScaledScreenParams.x / _ScaledScreenParams.y;
    d.y *= 0.85;
    float dekat = saturate((p.w - jauh - 0.6) * 1.2) * smoothstep(-0.65, -0.35, wsY - _TQ_Pemain.y);
    float a = lerp(1.0, smoothstep(0.12, 0.23, length(d)), dekat);
    clip(a - DitherTQ(positionCS.xy));
}

float3 Goyang(float3 ws, float kuat, float tinggi)
{
    float f = _TQ_Angin.w * 1.7 + dot(ws.xz, float2(0.35, 0.27));
    float g = (sin(f) * 0.6 + sin(f * 2.3 + 1.3) * 0.25 + 0.35) * (1 + 1.4 * HembusTQ(ws.xz));
    // Rumput dan bunga rebah menjauhi kaki pemain.
    float2 d = ws.xz - _TQ_Pemain.xz; float j = length(d), kaki = ws.y - _TQ_Pemain.y + 0.95;
    float injak = _TQ_Pemain.w * (1 - smoothstep(0.15, 0.85, j)) * step(-0.4, kaki) * step(kaki, 1.0) * min(tinggi, 0.3);
    ws.xz += _TQ_Angin.xy * (g * kuat * tinggi * _TQ_Angin.z) + d / max(j, 0.05) * injak * 1.7;
    ws.y -= abs(g) * kuat * tinggi * 0.12 * _TQ_Angin.z + injak * 1.3;
    return ws;
}

// Zona misi yang belum pulih kehilangan warna, dengan garis tepi yang bergetar.
half3 WarnaZona(half3 c, float3 ws)
{
    for (int i = 0; i < 4; i++)
    {
        float4 z = _TQ_Zona[i];
        if (z.w < 0.002) continue;
        float r = length((ws.xz - float2(z.x, z.z)) * float2(1.0, 1.15));
        float tepi = z.y * (1.0 + 0.02 * sin(ws.x * 3.1 + _TQ_Angin.w * 5.0) + 0.02 * sin(ws.z * 4.3 - _TQ_Angin.w * 4.0));
        float k = saturate((tepi - r) * 0.55) * z.w;
        half l = dot(c, half3(0.3, 0.55, 0.15));
        c = lerp(c, l * _TQ_WarnaRusak.rgb * 1.15, k * 0.82);
        c += _TQ_WarnaRusak.rgb * (exp(-abs(r - tepi) * 5.0) * 0.55 * z.w);
    }
    return c;
}

// Mengganti rona kain biru pada kostum: k = (rona, kejenuhan, terang, aktif).
half3 GantiKostum(half3 c, half4 k)
{
    if (k.w < 0.5) return c;
    half mx = max(c.r, max(c.g, c.b)), mn = min(c.r, min(c.g, c.b)), d = mx - mn + 1e-4;
    half h = mx == c.r ? (c.g - c.b) / d : mx == c.g ? 2 + (c.b - c.r) / d : 4 + (c.r - c.g) / d;
    h = frac(h / 6 + 1);
    half s = d / (mx + 1e-4);
    half m = smoothstep(0.50, 0.54, h) * (1 - smoothstep(0.70, 0.76, h)) * smoothstep(0.18, 0.34, s);
    half3 rgb = saturate(abs(frac(k.x + half3(0, 2.0 / 3.0, 1.0 / 3.0)) * 6 - 3) - 1);
    half3 baru = saturate(mx * k.z * 1.12) * lerp(half3(1, 1, 1), rgb, saturate(s * k.y));
    return lerp(c, baru, m);
}

half3 AmbienTQ(half3 n) { return lerp(_TQ_AmbienBawah.rgb, _TQ_AmbienAtas.rgb, n.y * 0.5h + 0.5h); }

// ao = teduh celah yang dipanggang di Blender: penuh pada cahaya langit, sebagian pada cahaya langsung.
half3 CahayaAoTQ(float3 ws, half3 n, half bungkus, half ao, out half bayang)
{
    Light m = GetMainLight(TransformWorldToShadowCoord(ws));
    half s = saturate((dot(n, m.direction) + bungkus) / (1.0h + bungkus));
    bayang = m.shadowAttenuation;
    m.color *= BayangAwan(ws);
    half3 l = AmbienTQ(n) * ao + m.color * (s * m.shadowAttenuation * lerp(1.0h, ao, 0.35h));
    #ifdef _ADDITIONAL_LIGHTS
    uint jml = GetAdditionalLightsCount();
    for (uint i = 0u; i < jml; ++i)
    {
        Light a = GetAdditionalLight(i, ws);
        l += a.color * (lerp(1.0h, ao, 0.6h) * a.distanceAttenuation * saturate((dot(n, a.direction) + 0.45h) / 1.45h));
    }
    #endif
    return l;
}

half3 CahayaTQ(float3 ws, half3 n, half bungkus, out half bayang) { return CahayaAoTQ(ws, n, bungkus, 1.0h, bayang); }
#endif
