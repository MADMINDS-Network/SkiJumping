Shader "SkiJumping/Alpine"
{
    SubShader
    {
        Tags { "RenderType"="Opaque" "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.core/ShaderLibrary/Color.hlsl"

            struct Varyings
            {
                float4 clip : SV_POSITION;
                half3 colour : COLOR;
                half3 normal : TEXCOORD0;
                float3 world : TEXCOORD1;
            };

            Varyings Vert(float4 vertex : POSITION, half3 normal : NORMAL, half4 colour : COLOR)
            {
                Varyings o;
                o.world = TransformObjectToWorld(vertex.xyz);
                o.clip = TransformWorldToHClip(o.world);
                o.normal = TransformObjectToWorldNormal(normal);
                o.colour = colour.rgb;
                return o;
            }

            half4 Frag(Varyings i, FRONT_FACE_TYPE face : FRONT_FACE_SEMANTIC) : SV_Target
            {
                half3 n = i.normal * IS_FRONT_VFACE(face, 1.0h, -1.0h);
                half sun = saturate(dot(n, half3(-0.53h,0.79h,0.31h)));
                half3 shade = lerp(half3(0.56h,0.70h,0.86h), half3(1.09h,1.07h,1.03h), sun);
                half3 colour = i.colour * shade + half3(0.026h,0.038h,0.06h) * saturate(0.45h - n.y);
                float depth = distance(i.world, _WorldSpaceCameraPos);
                float haze = 1.0 - exp2(-max(depth - 14.0, 0.0) * 0.0022);
                colour = lerp(colour, half3(0.77h,0.87h,0.97h), haze);
                #ifndef UNITY_COLORSPACE_GAMMA
                colour = SRGBToLinear(saturate(colour));
                #endif
                return half4(colour, 1.0h);
            }
            ENDHLSL
        }
    }
}
