#ifndef TQ_DUNIA_BERSAMA
#define TQ_DUNIA_BERSAMA
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/SampleScreenSpaceReflection.hlsl"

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
float4 _TQ_AmbienX, _TQ_AmbienZ;       // cahaya sekitar dari foto langit: seberapa lebih terang sisi timur dan utara
float4 _TQ_PantulSet;   // x = kuat pantulan langit, y = campuran ke foto kedua, z = 1 mutu Tinggi, w = banyak genangan
float4 _TQ_PantulPutar; // xy = cos dan sin putaran foto pertama, zw = foto kedua
TEXTURECUBE(_TQ_PantulA); TEXTURECUBE(_TQ_PantulB);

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

half3 AmbienTQ(half3 n)
{
    return lerp(_TQ_AmbienBawah.rgb, _TQ_AmbienAtas.rgb, n.y * 0.5h + 0.5h) * max(0.35h, 1 + _TQ_AmbienX.rgb * n.x + _TQ_AmbienZ.rgb * n.z);
}

// Pantulan foto langit; makin kasar permukaannya makin buram.
half3 PantulLangitTQ(half3 r, half kasar)
{
    half m = kasar * (1.7h - 0.7h * kasar) * 6;
    half3 c = SAMPLE_TEXTURECUBE_LOD(_TQ_PantulA, sampler_LinearClamp, half3(r.x * _TQ_PantulPutar.x - r.z * _TQ_PantulPutar.y, r.y, r.x * _TQ_PantulPutar.y + r.z * _TQ_PantulPutar.x), m).rgb;
    if (_TQ_PantulSet.y > 0.004)
        c = lerp(c, SAMPLE_TEXTURECUBE_LOD(_TQ_PantulB, sampler_LinearClamp, half3(r.x * _TQ_PantulPutar.z - r.z * _TQ_PantulPutar.w, r.y, r.x * _TQ_PantulPutar.w + r.z * _TQ_PantulPutar.z), m).rgb, _TQ_PantulSet.y);
    return c * _TQ_PantulSet.x;
}

// Pantulan benda di layar bila ada, selebihnya langit.
half3 PantulTQ(float4 cs, float3 ws, half3 r, half kasar)
{
    half3 c = PantulLangitTQ(r, kasar);
    half4 l = GetScreenSpaceReflection(GetNormalizedScreenSpaceUV(cs), ws, kasar);
    return lerp(c, l.rgb, l.a);
}

// Genangan di permukaan datar: mengisi celah yang rendah dulu. Nilai 0..1; tepi = tanah basah di sekelilingnya.
half GenangTQ(float3 ws, half datar, half tinggi, out half basah)
{
    basah = 0;
    if (_TQ_PantulSet.w < 0.01 || datar < 0.9) return 0;
    // Dua lapis derau yang diputar supaya letaknya tidak berulang di sepanjang jalan.
    float2 p = ws.xz, q = float2(p.x * 0.8 + p.y * 0.6, p.y * 0.8 - p.x * 0.6);
    half a = SAMPLE_TEXTURE2D_LOD(_TQ_AwanTex, sampler_LinearRepeat, p * 0.031 + 0.37, 0).b, b = SAMPLE_TEXTURE2D_LOD(_TQ_AwanTex, sampler_LinearRepeat, q * 0.019 + float2(0.11, 0.62), 0).b;
    half c = SAMPLE_TEXTURE2D_LOD(_TQ_AwanTex, sampler_LinearRepeat, p * 0.131, 0).r;
    half n = a * 0.45 + b * 0.4 + c * 0.15 + (0.5 - tinggi) * 0.05, batas = lerp(0.75, 0.505, _TQ_PantulSet.w);
    basah = smoothstep(batas - 0.05, batas, n);
    return smoothstep(batas, batas + 0.022, n) * smoothstep(0.93, 0.985, datar);
}

// Semua yang menentukan rupa satu titik permukaan.
struct BidangTQ
{
    half3 alb, n;
    half kasar;    // 0 cermin .. 1 kesat
    half logam;    // 1 = pantulan memakai warna bahan
    half pantul;   // pantulan tambahan untuk kaca dan kristal
    half ao;       // teduh celah
    half bungkus;  // cahaya yang membungkus ke sisi teduh
    half tembus;   // cahaya matahari yang menembus dari belakang (daun, kain, kristal)
};

half KilauTQ(half3 n, half3 v, half3 l, half kasar)
{
    float a = max(kasar * kasar, 0.02), a2 = a * a;
    float3 h = SafeNormalize(float3(l) + float3(v));
    float nh = saturate(dot(n, h)), lh = saturate(dot(l, h)), d = nh * nh * (a2 - 1) + 1.00001;
    return min(a2 / (d * d * max(0.1, lh * lh) * (a * 4 + 2)), 24);
}

half3 SinarTQ(float4 cs, float3 ws, half3 v, BidangTQ b, out half bayang)
{
    Light m = GetMainLight(TransformWorldToShadowCoord(ws));
    half aoLangsung = 1;
    #if defined(_SCREEN_SPACE_OCCLUSION)
    AmbientOcclusionFactor o = GetScreenSpaceAmbientOcclusion(GetNormalizedScreenSpaceUV(cs));
    b.ao = min(b.ao, o.indirectAmbientOcclusion); aoLangsung = o.directAmbientOcclusion;
    #endif
    bayang = m.shadowAttenuation;
    m.color *= BayangAwan(ws);
    half3 alb = b.alb * (1 - b.logam), f0 = lerp(0.04h, b.alb, b.logam) + b.pantul * 0.45h;
    half s = saturate((dot(b.n, m.direction) + b.bungkus) / (1.0h + b.bungkus));
    half3 surya = m.color * (m.shadowAttenuation * aoLangsung);
    half3 c = alb * (AmbienTQ(b.n) * b.ao + surya * (s * lerp(1.0h, b.ao, 0.35h)));
    c += surya * f0 * (KilauTQ(b.n, v, m.direction, b.kasar) * saturate(dot(b.n, m.direction)));
    if (b.tembus > 0.001)
    {
        half t = pow(saturate(-dot(v, normalize(m.direction + b.n * 0.3h))), 5) * 1.5h + saturate(-dot(b.n, m.direction)) * 0.3h;
        c += b.alb * m.color * (t * b.tembus * lerp(0.35h, 1.0h, m.shadowAttenuation) * b.ao);
    }
    #ifdef _ADDITIONAL_LIGHTS
    uint jml = GetAdditionalLightsCount();
    for (uint i = 0u; i < jml; ++i)
    {
        Light a = GetAdditionalLight(i, ws);
        half3 w = a.color * a.distanceAttenuation;
        c += alb * w * (lerp(1.0h, b.ao, 0.6h) * saturate((dot(b.n, a.direction) + 0.45h) / 1.45h));
        if (_TQ_PantulSet.z > 0.5 && b.kasar < 0.75) c += w * f0 * (KilauTQ(b.n, v, a.direction, max(b.kasar, 0.12h)) * saturate(dot(b.n, a.direction)));
    }
    #endif
    // Pantulan lingkungan. Celah yang teduh tidak ikut memantulkan langit.
    half miring = pow(1 - saturate(dot(b.n, v)), 4), halus = 1 - b.kasar;
    half3 kuat = lerp(f0, max(f0, halus), miring) / (b.kasar * b.kasar * b.kasar * b.kasar + 1);
    c += PantulTQ(cs, ws, reflect(-v, b.n), b.kasar) * kuat * lerp(b.ao * b.ao, 1, halus * 0.3h);
    c += alb * surya * (miring * 0.10h);
    return c;
}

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
