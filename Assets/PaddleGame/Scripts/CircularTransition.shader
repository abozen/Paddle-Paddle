Shader "Custom/CircularTransition"
{
    Properties
    {
        _MainTex ("Texture", 2D) = "white" {}
        _Color ("Color", Color) = (0, 0, 0, 1)
        _Radius ("Radius", Range(0, 1)) = 0
        _Center ("Center", Vector) = (0.5, 0.5, 0, 0)
        _Softness ("Softness", Range(0, 0.5)) = 0.1
        _Invert ("Invert", Range(0, 1)) = 0
    }
    SubShader
    {
        Tags 
        { 
            "RenderType"="Transparent" 
            "Queue"="Overlay" 
            "IgnoreProjector"="True"
            "PreviewType"="Plane"
        }
        
        Cull Off
        Lighting Off
        ZWrite Off
        ZTest Always
        Blend SrcAlpha OneMinusSrcAlpha
        
        Pass
        {
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma target 2.0
            
            #include "UnityCG.cginc"
            
            struct appdata
            {
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
                float4 color : COLOR;
            };
            
            struct v2f
            {
                float2 uv : TEXCOORD0;
                float4 vertex : SV_POSITION;
                float4 color : COLOR;
            };
            
            sampler2D _MainTex;
            float4 _MainTex_ST;
            fixed4 _Color;
            float _Radius;
            float4 _Center;
            float _Softness;
            float _Invert;
            
            v2f vert (appdata v)
            {
                v2f o;
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = TRANSFORM_TEX(v.uv, _MainTex);
                o.color = v.color;
                return o;
            }
            
            fixed4 frag (v2f i) : SV_Target
            {
                fixed4 col = tex2D(_MainTex, i.uv) * i.color * _Color;
                
                // Calculate distance from center
                float2 center = _Center.xy;
                float2 uv = i.uv;
                float dist = distance(uv, center);
                
                // Normalize distance to 0-1 range (corner distance is sqrt(0.5) = 0.707)
                // Use a slightly larger value to ensure full coverage
                float maxDist = 0.8;
                dist = dist / maxDist;
                
                // Create circular mask
                // When _Invert = 0: show circle (hide outside)
                // When _Invert = 1: hide circle (show outside)
                float mask;
                
                if (_Invert > 0.5)
                {
                    // Hide center circle (fade to black from outside)
                    mask = smoothstep(_Radius - _Softness, _Radius + _Softness, dist);
                }
                else
                {
                    // Show center circle (fade from black from inside)
                    mask = 1.0 - smoothstep(_Radius - _Softness, _Radius + _Softness, dist);
                }
                
                // Apply mask to alpha
                col.a *= mask;
                
                return col;
            }
            ENDCG
        }
    }
    
    Fallback "UI/Default"
} 