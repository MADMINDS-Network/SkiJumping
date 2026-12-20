Shader "SkiJumping/WinterSky"
{
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct Varyings { float4 clip : SV_POSITION; float3 direction : TEXCOORD0; };
            Varyings Vert(float3 vertex : POSITION)
            {
                Varyings o;
                o.clip = TransformObjectToHClip(vertex);
                o.direction = vertex;
                return o;
            }
            half4 Frag(Varyings i) : SV_Target
            {
                float3 v = normalize(i.direction);
                half3 sky = lerp(half3(0.88h,0.94h,0.98h), half3(0.12h,0.49h,0.79h),
                    smoothstep(-0.10, 0.58, v.y));
                float sunlight = saturate(dot(v, normalize(float3(-0.5, 0.38, 1))));
                sky += half3(0.35h,0.28h,0.16h) * (pow(sunlight, 12) + pow(sunlight, 256));
                #ifndef UNITY_COLORSPACE_GAMMA
                sky = SRGBToLinear(saturate(sky));
                #endif
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
}
