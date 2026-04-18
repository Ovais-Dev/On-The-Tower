Shader "UI/BlurredPanel"
{
    Properties
    {
        _MainTex("Base (RGB)", 2D) = "white" {}
        _BlurSize("Blur Size", Float) = 2.0
    }

        SubShader
        {
            Tags { "Queue" = "Transparent" "IgnoreProjector" = "True" "RenderType" = "Transparent" }
            Blend SrcAlpha OneMinusSrcAlpha
            Lighting Off
            Cull Off
            ZWrite Off

            Pass
            {
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #include "UnityCG.cginc"

                sampler2D _MainTex;
                float4 _MainTex_ST;
                float _BlurSize;

                struct appdata
                {
                    float4 vertex : POSITION;
                    float2 uv : TEXCOORD0;
                };

                struct v2f
                {
                    float4 vertex : SV_POSITION;
                    float2 uv : TEXCOORD0;
                };

                v2f vert(appdata v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = v.uv * _MainTex_ST.xy + _MainTex_ST.zw;
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    float2 uv = i.uv;
                    float2 offset = float2(_BlurSize / 512.0, _BlurSize / 512.0); // adjust for resolution

                    fixed4 col = fixed4(0,0,0,0);
                    col += tex2D(_MainTex, uv + offset * float2(-1, -1)) * 0.0625;
                    col += tex2D(_MainTex, uv + offset * float2(0, -1)) * 0.125;
                    col += tex2D(_MainTex, uv + offset * float2(1, -1)) * 0.0625;

                    col += tex2D(_MainTex, uv + offset * float2(-1,  0)) * 0.125;
                    col += tex2D(_MainTex, uv + offset * float2(0,  0)) * 0.25;
                    col += tex2D(_MainTex, uv + offset * float2(1,  0)) * 0.125;

                    col += tex2D(_MainTex, uv + offset * float2(-1,  1)) * 0.0625;
                    col += tex2D(_MainTex, uv + offset * float2(0,  1)) * 0.125;
                    col += tex2D(_MainTex, uv + offset * float2(1,  1)) * 0.0625;

                    return col;
                }
                ENDCG
            }
        }
}
