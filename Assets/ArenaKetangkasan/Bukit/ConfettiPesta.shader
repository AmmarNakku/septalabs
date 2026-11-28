Shader "Tupi/Confetti Pesta"
{
    SubShader
    {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Off
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            struct Input
            {
                float4 position : POSITION;
                fixed4 color : COLOR;
            };

            struct Interpolator
            {
                float4 position : SV_POSITION;
                fixed4 color : COLOR;
            };

            Interpolator Vertex(Input input)
            {
                Interpolator output;
                output.position = UnityObjectToClipPos(input.position);
                output.color = input.color;
                return output;
            }

            fixed4 Fragment(Interpolator input) : SV_Target
            {
                return input.color;
            }
            ENDCG
        }
    }
}
