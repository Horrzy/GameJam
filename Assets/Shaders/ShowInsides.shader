Shader "Show Insides Transparent" {
    Properties {
        _Color ("Main Color", Color) = (1,1,1,0.3)
    }
    SubShader {
        Tags { "Queue" = "Transparent" "RenderType" = "Transparent" }
        Cull Front // Vykresluje vnitřní strany
        ZWrite Off
        Blend SrcAlpha OneMinusSrcAlpha

        CGPROGRAM
        #pragma surface surf Lambert alpha:fade vertex:vert
        
        struct Input {
            float4 color : COLOR;
        };

        fixed4 _Color;

        void vert(inout appdata_full v) {
            v.normal.xyz = v.normal * -1;
        }

        void surf (Input IN, inout SurfaceOutput o) {
            o.Albedo = _Color.rgb;
            o.Alpha = _Color.a;
        }
        ENDCG
    }
    Fallback "Diffuse"
}