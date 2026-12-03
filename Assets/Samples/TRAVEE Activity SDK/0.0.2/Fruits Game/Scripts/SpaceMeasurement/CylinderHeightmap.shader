Shader "Custom/CylinderHeightmapPointLight_VR"
{
    Properties
    {
        _MainTex ("Base Texture", 2D) = "white" {}
        _Heightmap ("Heightmap", 2D) = "gray" {}
        _HeightScale ("Height Scale", Float) = 1.0
        _MinimumDistance ("Minimum Distance", Float) = 0.3
        _LightPos ("Point Light Position", Vector) = (0, 2, 0, 1)
        _LightColor ("Light Color", Color) = (1,1,1,1)
        _Ambient ("Ambient Color", Color) = (0.2,0.2,0.2,1)
        _NormalOffset ("Normal Sample Offset", Float) = 0.002
        _Transparency ("Transparency", Range(0,1)) = 0.1
        _CustomDepthTex ("Custom Depth Texture", 2D) = "white" {}
    }
    SubShader
    {
Tags { "RenderType"="Transparent" "Queue"="Transparent" }
        LOD 200

        // Pass
        // {
        //     ZWrite Off
        //     ZTest LEqual
        //     Cull Back
        //     ColorMask RGBA
        //     Blend Off

        //     CGPROGRAM
        //     #pragma vertex vert
        //     #pragma fragment fragDepth
        //     #pragma multi_compile_instancing
        //     #pragma multi_compile _ UNITY_SINGLE_PASS_STEREO
        //     #include "UnityCG.cginc"

        //     sampler2D _Heightmap;
        //     float _HeightScale;
        //     float _MinimumDistance;

        //     struct appdata
        //     {
        //         float4 pos : POSITION;
        //         float2 uv : TEXCOORD0;
        //         UNITY_VERTEX_INPUT_INSTANCE_ID
        //     };

        //     struct v2fDepth
        //     {
        //         float4 pos : SV_POSITION;
        //         float2 uv : TEXCOORD0;
        //         UNITY_VERTEX_OUTPUT_STEREO
        //     };

        //     v2fDepth vert(appdata v)
        //     {
        //         v2fDepth o;
        //         UNITY_SETUP_INSTANCE_ID(v);
        //         UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

        //         float2 uv = v.uv;
        //         float h = tex2Dlod(_Heightmap, float4(uv, 0, 0)).r * _HeightScale;
        //         float radius = max(h, _MinimumDistance);

        //         float4 vertexPos = v.pos;
        //         float2 dir = normalize(float2(vertexPos.x, vertexPos.z));
        //         vertexPos.xz = dir * radius;

        //         o.pos = UnityObjectToClipPos(vertexPos);
        //         return o;
        //     }

        //     fixed4 fragDepth(v2fDepth i) : SV_Target
        //     {
        //         float clipZ = i.pos.z;
        //         float clipW = i.pos.w;
        //         float depth01 = clipZ / clipW * 0.5 + 0.5;

        //         return fixed4(depth01, depth01, depth01, 1.0);
        //     }
        //     ENDCG
        // }

        Pass
        {
            ZWrite Off
            ZTest LEqual
            Blend One  OneMinusSrcAlpha
            Cull Back


            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #pragma multi_compile_instancing
            #pragma multi_compile _ UNITY_SINGLE_PASS_STEREO

            #include "UnityCG.cginc"

            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                UNITY_VERTEX_INPUT_INSTANCE_ID
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 screenPos : TEXCOORD1;
                float3 cylinderPos : TEXCOORD2;
                float3 worldPos : TEXCOORD3;
                UNITY_VERTEX_OUTPUT_STEREO
            };

            sampler2D _MainTex;
            sampler2D _Heightmap;
            float _HeightScale;
            float _MinimumDistance;
            float4 _LightPos;
            float4 _LightColor;
            float4 _Ambient;
            float _NormalOffset;
            float _Transparency;
            sampler2D _CustomDepthTex;

            float3 ReconstructPosition(float2 uv, float baseY)
            {
                float h = tex2Dlod(_Heightmap, float4(uv, 0, 0)).r * _HeightScale;
                float radius = max(h, _MinimumDistance);

                float angle = uv.x * 2.0 * UNITY_PI; // assume uv.x is angular coord
                float x = cos(angle) * radius;
                float z = sin(angle) * radius;
                float y = (uv.y - 0.5) * 2.0; // map [0..1] uv.y to height

                return float3(x, y * baseY, z);
            }

            v2f vert (appdata v)
            {
                v2f o;
                UNITY_SETUP_INSTANCE_ID(v);
                UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);

                float2 uv = v.uv;
                float h = tex2Dlod(_Heightmap, float4(uv, 0, 0)).r * _HeightScale;
                float radius = max(h, _MinimumDistance);

                v.vertex.xz = normalize(float2(v.vertex.x, v.vertex.z)) * radius;

                o.cylinderPos = v.vertex.xyz;
                o.worldPos = mul(unity_ObjectToWorld, v.vertex).xyz;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.screenPos = ComputeScreenPos(v.vertex);
                o.uv = uv;
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // Ensure stereo macros are OK for single-pass instanced
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);

                // compute screen UV to sample the custom depth texture
                float2 screenUV = i.screenPos.xy / i.screenPos.w;
                // flip Y on some platforms if needed (Unity handles it inside ComputeScreenPos in many cases).
                // Sample the custom depth texture (we expect depth stored as depth01 in R)
                float sceneDepth = tex2D(_CustomDepthTex, screenUV).r;

                // Compute our own depth value in the same representation
                // i.pos is clip-space SV_POSITION — calculate clipZ/clipW normalized to [0,1] as we did in depth pass
                float clipZ = i.vertex.z;
                float clipW = i.vertex.w;
                float myDepth = clipZ / clipW * 0.5 + 0.5;

                // Manual depth test: if our fragment is behind what's stored in the custom depth texture, discard.
                // Add a small epsilon to avoid z-fighting / self-occlusion flicker
                const float DEPTH_EPS = 0.0005;
                // if (myDepth > sceneDepth + DEPTH_EPS) {
                //     discard;
                // }

                fixed4 baseCol = tex2D(_MainTex, i.uv);

                // Reconstruct displaced positions for normal calc
                float3 pos = i.worldPos;
                float3 posU = mul(unity_ObjectToWorld, float4(ReconstructPosition(i.uv + float2(_NormalOffset, 0), 1.0), 1)).xyz;
                float3 posV = mul(unity_ObjectToWorld, float4(ReconstructPosition(i.uv + float2(0, _NormalOffset), 1.0), 1)).xyz;

                // Tangents
                float3 tangentU = posU - pos;
                float3 tangentV = posV - pos;

                // Proper normal
                float3 normal = normalize(cross(tangentV, tangentU));

                // Light direction
                float3 lightDir = normalize(_LightPos.xyz - pos);

                // Diffuse lighting
                float NdotL = saturate(dot(normal, lightDir));
                float3 diffuse = baseCol.rgb * _LightColor.rgb * NdotL;

                // Final color
                float3 finalColor = diffuse + baseCol.rgb * _Ambient.rgb;
                // finalColor = (0.5 - saturate ( length(i.cylinderPos.xz) - _MinimumDistance) / _HeightScale) * finalColor;

                float dist = length(i.cylinderPos.xz);
                float falloff = dist - _MinimumDistance;
                // float transparency = _Transparency;
                float transparency = min(exp(-2 * max(falloff, 0.0)), 1 - _Transparency);

// return fixed4(normal * 0.5 + 0.5, 1.0);
                return fixed4(finalColor, transparency);
            }
            ENDCG
        }
    }
}
