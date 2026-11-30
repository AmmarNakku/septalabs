Shader "Tupi/Langit Cerah"
{
    Properties
    {
        _WarnaAtas ("Biru langit", Color) = (0.27, 0.63, 0.92, 1)
        _WarnaCakrawala ("Warna cakrawala", Color) = (0.78, 0.91, 0.98, 1)
        _PutihAwan ("Putih awan", Color) = (1.0, 0.99, 0.95, 1)
        _BayanganAwan ("Bayangan awan", Color) = (0.79, 0.87, 0.96, 1)
    }

    SubShader
    {
        Tags { "Queue" = "Background" "RenderType" = "Background" "PreviewType" = "Skybox" }
        Cull Off
        ZWrite Off

        Pass
        {
            CGPROGRAM
            #pragma vertex Vertex
            #pragma fragment Fragment
            #include "UnityCG.cginc"

            half4 _WarnaAtas, _WarnaCakrawala, _PutihAwan, _BayanganAwan;

            struct Masukan
            {
                float4 posisi : POSITION;
            };

            struct Interpolator
            {
                float4 posisi : SV_POSITION;
                float3 arah : TEXCOORD0;
            };

            Interpolator Vertex(Masukan input)
            {
                Interpolator output;
                output.posisi = UnityObjectToClipPos(input.posisi);
                output.arah = input.posisi.xyz;
                return output;
            }

            float Elips(float2 p, float2 pusat, float2 ukuran)
            {
                return length((p - pusat) / ukuran);
            }

            half4 Awan(float azimut, float tinggi, float jumlah, float pusat, float tebal)
            {
                float bagian = azimut * jumlah;
                float indeks = floor(bagian);
                float acak = frac(sin(indeks * 39.87 + jumlah) * 1127.7);
                float geser = (acak - .5) * .19;
                float2 p = float2((frac(bagian) - .5 - geser) / (.29 + .08 * acak),
                    (tinggi - pusat - (acak - .5) * tebal) / tebal);

                float bentuk = Elips(p, float2(-.10, -.24), float2(.93, .44));
                bentuk = min(bentuk, Elips(p, float2(-.53, -.01), float2(.43, .53)));
                bentuk = min(bentuk, Elips(p, float2(-.09, .29), float2(.51, .65)));
                bentuk = min(bentuk, Elips(p, float2(.38, .05), float2(.43, .52)));
                bentuk = min(bentuk, Elips(p, float2(.70, -.21), float2(.30, .34)));

                half cahaya = smoothstep(-.55, .4, p.y - p.x * .14);
                half mask = (1.0 - smoothstep(.93, 1.04, bentuk)) * smoothstep(.012, .075, tinggi);
                return half4(lerp(_BayanganAwan.rgb, _PutihAwan.rgb, cahaya), mask);
            }

            half4 Fragment(Interpolator input) : SV_Target
            {
                float3 arah = normalize(input.arah);
                half biru = pow(saturate(arah.y), .52);
                half3 warna = lerp(_WarnaCakrawala.rgb, _WarnaAtas.rgb, biru);
                float azimut = frac(atan2(arah.z, arah.x) * .159154943 + .5);

                half4 jauh = Awan(frac(azimut + .033), arah.y, 13.0, .087, .029);
                warna = lerp(warna, jauh.rgb, jauh.a * .68);
                half4 dekat = Awan(azimut, arah.y, 7.0, .29, .098);
                warna = lerp(warna, dekat.rgb, dekat.a);
                return half4(warna, 1);
            }
            ENDCG
        }
    }
    Fallback Off
}
