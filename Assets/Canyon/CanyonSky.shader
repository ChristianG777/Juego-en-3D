Shader "Christian/Canyon Sky"
{
    Properties
    {
        _Zenith ("Zenith", Color) = (0.20, 0.24, 0.40, 1)
        _MidSky ("Middle", Color) = (0.61, 0.34, 0.47, 1)
        _Horizon ("Horizon", Color) = (1.0, 0.65, 0.40, 1)
        _Sun ("Sun", Color) = (1.0, 0.86, 0.61, 1)
        _SunDirection ("Sun Direction", Vector) = (-0.17, 0.23, 1, 0)
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            CGPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "UnityCG.cginc"

            float4 _Zenith, _MidSky, _Horizon, _Sun, _SunDirection;

            struct Varyings
            {
                float4 position : SV_POSITION;
                float3 direction : TEXCOORD0;
            };

            Varyings Vert(float4 vertex : POSITION)
            {
                Varyings output;
                output.position = UnityObjectToClipPos(vertex);
                output.direction = vertex.xyz;
                return output;
            }

            half4 Frag(Varyings input) : SV_Target
            {
                float3 direction = normalize(input.direction);
                float elevation = saturate(direction.y);
                float3 sky = lerp(_Horizon.rgb, _MidSky.rgb, smoothstep(0.03, 0.43, elevation));
                sky = lerp(sky, _Zenith.rgb, smoothstep(0.29, 0.92, elevation));
                float facingSun = saturate(dot(direction, normalize(_SunDirection.xyz)));
                float glow = pow(facingSun, 28) * 0.28;
                float disk = smoothstep(0.9981, 0.9986, facingSun);
                sky = lerp(sky, _Sun.rgb, glow);
                return half4(lerp(sky, _Sun.rgb, disk), 1);
            }
            ENDCG
        }
    }
}
