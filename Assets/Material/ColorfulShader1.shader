Shader "Custom/ColorizeShader"
{
    Properties
    {
        _MainTex("Texture", 2D) = "white" {}
        _Color1("Color 1", Color) = (1,1,1,1)
        _Color2("Color 2", Color) = (1,0,0,1)
        _Color3("Color 3", Color) = (0,1,0,1)
        _Color4("Color 4", Color) = (0,0,1,1)
    }

        SubShader
        {
            Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
            Blend SrcAlpha OneMinusSrcAlpha
            ZWrite Off
            Cull Off

            Pass
            {
                CGPROGRAM
                #pragma vertex vert
                #pragma fragment frag
                #include "UnityCG.cginc"

                struct appdata_t
                {
                    float4 vertex : POSITION;
                    float2 uv : TEXCOORD0;
                };

                struct v2f
                {
                    float2 uv : TEXCOORD0;
                    float4 vertex : SV_POSITION;
                };

                sampler2D _MainTex;
                float4 _MainTex_ST;
                fixed4 _Color1;
                fixed4 _Color2;
                fixed4 _Color3;
                fixed4 _Color4;

                v2f vert(appdata_t v)
                {
                    v2f o;
                    o.vertex = UnityObjectToClipPos(v.vertex);
                    o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                    return o;
                }

                fixed4 frag(v2f i) : SV_Target
                {
                    fixed4 texColor = tex2D(_MainTex, i.uv);

                // Discard transparent pixels
                if (texColor.a < 0.01)
                    discard;

                float grayscale = dot(texColor.rgb, float3(0.299, 0.587, 0.114));
                fixed4 finalColor;

                if (grayscale < 0.25)
                    finalColor = _Color1;
                else if (grayscale < 0.5)
                    finalColor = _Color2;
                else if (grayscale < 0.75)
                    finalColor = _Color3;
                else
                    finalColor = _Color4;

                finalColor.a = texColor.a; // preserve original alpha
                return finalColor;
            }
            ENDCG
        }
        }
}
