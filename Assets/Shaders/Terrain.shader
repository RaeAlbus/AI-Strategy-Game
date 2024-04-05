Shader "Custom/TerrainWithHeightColoring"
{
    Properties
    {
        _LowColor ("Low Color", Color) = (0,0,1,1)
        _HighColor ("High Color", Color) = (1,0,0,1)
        _MainTex ("Albedo (RGB)", 2D) = "white" {}
        _Glossiness ("Smoothness", Range(0,1)) = 0.5
        _Metallic ("Metallic", Range(0,1)) = 0.0
        _MinHeight ("Minimum Height", Float) = 0.0
        _MaxHeight ("Maximum Height", Float) = 1.0
    }
    SubShader
    {
        Tags { "RenderType"="Opaque" }
        LOD 200

        CGPROGRAM
        // Physically based Standard lighting model, and enable shadows on all light types
        #pragma surface surf Standard fullforwardshadows

        // Use shader model 3.0 target, to get nicer looking lighting
        #pragma target 3.0

        sampler2D _MainTex;

        struct Input
        {
            float2 uv_MainTex;
            float height; // Assuming height is passed in somehow
        };

        half _Glossiness;
        half _Metallic;
        fixed4 _LowColor;
        fixed4 _HighColor;
        float _MinHeight;
        float _MaxHeight;

        void surf (Input IN, inout SurfaceOutputStandard o)
        {
            // Calculate the mix factor based on the height
            float mixFactor = clamp((IN.height - _MinHeight) / (_MaxHeight - _MinHeight), 0.0, 1.0);

            // Mix the low and high colors based on the height
            fixed4 mixedColor = lerp(_LowColor, _HighColor, mixFactor);

            // Albedo comes from a texture tinted by the mixed color
            fixed4 c = tex2D (_MainTex, IN.uv_MainTex) * mixedColor;
            o.Albedo = c.rgb;
            // Metallic and smoothness come from slider variables
            o.Metallic = _Metallic;
            o.Smoothness = _Glossiness;
            o.Alpha = c.a;
        }
        ENDCG
    }
    FallBack "Diffuse"
}
