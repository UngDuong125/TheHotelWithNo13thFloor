// Lớp phủ toàn màn hình khi Tỉnh táo thấp: viền tối lan từ góc vào giữa, cộng hạt nhiễu như ti vi mất sóng.
// Chỉ vẽ đè lên hình đã có, không đọc lại hình bên dưới, nên nhẹ trên điện thoại.
Shader "Hotel/SanityOverlay"
{
    Properties
    {
        [PerRendererData] _MainTex ("Texture", 2D) = "white" {}
        _Strength ("Độ mạnh", Range(0, 1)) = 0
        _EdgeColor ("Màu viền", Color) = (0.02, 0.01, 0.02, 1)
        _NoiseAmount ("Độ rõ của nhiễu", Range(0, 1)) = 0.3
        _NoiseSpeed ("Số lần đổi hạt mỗi giây", Float) = 14
    }
    SubShader
    {
        Tags { "Queue"="Transparent" "RenderType"="Transparent" "IgnoreProjector"="True" }
        Cull Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha

        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #include "UnityCG.cginc"

            struct appdata { float4 vertex : POSITION; float2 uv : TEXCOORD0; };
            struct v2f { float4 pos : SV_POSITION; float2 uv : TEXCOORD0; };

            float _Strength;
            fixed4 _EdgeColor;
            float _NoiseAmount;
            float _NoiseSpeed;

            v2f vert(appdata v)
            {
                v2f o;
                o.pos = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                return o;
            }

            // Số giả ngẫu nhiên từ 0 đến 1, cùng đầu vào thì luôn ra cùng kết quả.
            float hash(float2 p)
            {
                float3 q = frac(float3(p.xyx) * 0.1031);
                q += dot(q, q.yzx + 33.33);
                return frac((q.x + q.y) * q.z);
            }

            fixed4 frag(v2f i) : SV_Target
            {
                // 0 ở giữa màn hình, 1 ở bốn góc.
                float2 p = i.uv * 2 - 1;
                float distance = dot(p, p) * 0.5;

                float inner = lerp(1.0, 0.05, _Strength);
                float edge = smoothstep(inner, inner + 0.75, distance) * _Strength;

                // Mỗi hạt là một ô vuông nhỏ. Số khung chỉ chạy trong 0 đến 255 để hash không mất độ chính xác.
                float frame = fmod(floor(_Time.y * _NoiseSpeed), 256);
                float grain = hash(floor(i.uv * float2(480, 270)) + frame * 7.0);
                // Hạt phần lớn là tối, lác đác vài hạt sáng, để nhiễu không làm bạc cả màn hình.
                grain = grain * grain * grain * 0.5;
                // Một dải ngang trôi dần xuống, nhiễu đậm hơn trong dải.
                float band = smoothstep(0.9, 1.0, sin(i.uv.y * 5 + _Time.y * 1.5));
                float noise = _NoiseAmount * _Strength * (0.45 + 0.55 * band);

                // Viền nằm trên nhiễu, nên chỗ viền đặc thì không còn thấy hạt.
                float alpha = 1 - (1 - edge) * (1 - noise);
                float3 color = lerp(_EdgeColor.rgb, grain.xxx, noise * (1 - edge) / max(alpha, 0.0001));
                return fixed4(color, alpha);
            }
            ENDCG
        }
    }
}
