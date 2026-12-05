Shader "BirdLife/Day Cycle Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (.13,.4,.78,1)
        _Horizon ("Horizon", Color) = (.64,.8,.96,1)
        _Ground ("Ground", Color) = (.3,.33,.28,1)
        _Stars ("Star visibility", Range(0,1)) = 0
        _CloudMask ("Original woodland cloud mask", 2D) = "black" {}
        _CloudColor ("Cloud colour", Color) = (.93,.96,1,1)
        _CloudOpacity ("Cloud opacity", Range(0,3)) = 0
        _CloudRotation ("Cloud rotation (turns)", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile_instancing
            #include "UnityCG.cginc"
            struct appdata { float4 vertex : POSITION; UNITY_VERTEX_INPUT_INSTANCE_ID };
            struct v2f { float4 vertex : SV_POSITION; float3 direction : TEXCOORD0; UNITY_VERTEX_OUTPUT_STEREO };
            half4 _Zenith, _Horizon, _Ground;
            half _Stars;
            sampler2D _CloudMask;
            half4 _CloudColor;
            half _CloudOpacity;
            float _CloudRotation;
            v2f vert(appdata v)
            {
                v2f o; UNITY_SETUP_INSTANCE_ID(v); UNITY_INITIALIZE_VERTEX_OUTPUT_STEREO(o);
                o.vertex = UnityObjectToClipPos(v.vertex); o.direction = v.vertex.xyz; return o;
            }
            half4 frag(v2f i) : SV_Target
            {
                UNITY_SETUP_STEREO_EYE_INDEX_POST_VERTEX(i);
                float3 d = normalize(i.direction);
                half3 sky = lerp(_Horizon.rgb, _Zenith.rgb, smoothstep(0, .8, d.y));
                sky = lerp(_Ground.rgb, sky, smoothstep(-.15, .02, d.y));
                // Sparse analytic dots: one cell hash, no star objects, lights or textures.
                float3 grid = d * 190;
                float seed = frac(sin(dot(floor(grid), float3(127.1,311.7,74.7))) * 43758.5453);
                float3 delta = frac(grid) - .5;
                float dotSize = 1 - smoothstep(.08, .3, length(delta));
                float star = step(.989, seed) * dotSize * smoothstep(.03,.25,d.y);
                sky += star * _Stars * half3(.85,.9,1);
                // Same latitude/longitude orientation as the original Skybox/Panoramic.
                float2 cloudUV = float2(.5 - atan2(d.z,d.x) / (2 * UNITY_PI) + _CloudRotation,
                    1 - acos(clamp(d.y,-1,1)) / UNITY_PI);
                half cloud = saturate(tex2D(_CloudMask, cloudUV).r * _CloudOpacity) * smoothstep(0,.08,d.y);
                // Clouds take the profile's warm/cool lighting and softly obscure stars behind them.
                sky = lerp(sky, _CloudColor.rgb, cloud);
                return half4(sky, 1);
            }
            ENDHLSL
        }
    }
    Fallback Off
}
