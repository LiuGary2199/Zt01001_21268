Shader "Unlit/ColorLerp"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _A("A",Float) = 1
        _StartCol("_StartCol",color) = (1,1,1,1)
        _MidCol("_MidCol",color) = (1,1,1,1)
        _FinalCol("_FinalCol",color) = (1,1,1,1)
    }
    SubShader
    {
       Tags { "RenderType"="Opaque""Queue" = "Transparent"}
        ZWrite off
        Blend SrcAlpha OneMinusSrcAlpha
        LOD 100

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag

            #include "UnityCG.cginc"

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

            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _StartCol;
            fixed4 _MidCol;
            fixed4 _FinalCol;
            float _A;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);              
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
                _FinalCol.rgb = lerp(_StartCol.rgb,_MidCol.rgb,_A);
                return col;
            }
            ENDCG
        }
    }
}
