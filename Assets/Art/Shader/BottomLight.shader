Shader "Unlit/BottomLight"
{
    Properties
    {
        _MainCol("_MainCol",color) = (1,1,1,1)
        _MainTex ("Texture", 2D) = "white" {}
        _NoiseTex("_NoiseTex",2D) = "white"{}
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
                float2 uv_1 : TEXCOORD1;
            };

            struct v2f
            {
                float2 uv : TEXCOORD0;
                float2 uv_1 : TEXCOORD1;
                float4 vertex : SV_POSITION;
            };

            sampler2D _MainTex;
            sampler2D _NoiseTex;
            float4 _MainCol;
            float4 _MainTex_ST;
            float4 _NoiseTex_ST;

            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.uv_1 = TRANSFORM_TEX(v.uv_1, _NoiseTex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target
            {
                // sample the texture
                fixed4 col = tex2D(_MainTex, i.uv);
			    i.uv_1.y += _Time.y;
                fixed4 NoiseCol = tex2D(_NoiseTex, i.uv_1);
                col.rgb += NoiseCol.a *step(i.uv.y,0.88);
                return col;
            }
            ENDCG
        }
    }
}
