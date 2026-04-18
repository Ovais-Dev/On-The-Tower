Shader "Custom/BlurShader2018"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _BlurSize("Blur Size", Float) = 1.0
    }

        SubShader
        {
            Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
            Blend SrcAlpha OneMinusSrcAlpha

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
                    float2 uv : TEXCOORD0;
                    float4 vertex : SV_POSITION;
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
                    float2 offset = float2(_BlurSize / 512.0, _BlurSize / 512.0); // assuming 512px texture

                    fixed4 col = tex2D(_MainTex, uv) * 0.36;
                    col += tex2D(_MainTex, uv + offset) * 0.16;
                    col += tex2D(_MainTex, uv - offset) * 0.16;
                    col += tex2D(_MainTex, uv + offset * 2.0) * 0.08;
                    col += tex2D(_MainTex, uv - offset * 2.0) * 0.08;

                    return col;
                }
                ENDCG
            }
        }
}
