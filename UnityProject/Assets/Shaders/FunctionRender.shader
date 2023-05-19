Shader "Unlit/FunctionRender"{
    Properties{
        _MainTex ("Texture", 2D) = "white" {}
        [ToggleUI] _TimeDependent("Time dependent", float) = 1.0
        [ToggleUI] _AmplitudeDecrease("Amplitude descrease", float) = 1.0
        _WaveAmp ("Wave Amplitude", Range(0,0.3) ) = 0.1
        _TimeSpeed ("Time speed", Range(0,0.5) ) = 0.1
        _Frequency ("Frenquency", Range(0,10) ) = 1
    }
    SubShader{
        Tags { "RenderType"="Opaque" }
        
        Pass{
            CGPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            // make fog work
            #pragma multi_compile_fog

            #include "UnityCG.cginc"

            #define TAU 6.28318530718

            float _WaveAmp;
            float _TimeDependent;
            float _TimeSpeed;
            float _Frequency;
            float _AmplitudeDecrease;
            
            struct appdata{
                float4 vertex : POSITION;
                float2 uv : TEXCOORD0;
            };

            struct v2f{
                float2 uv : TEXCOORD0;
                UNITY_FOG_COORDS(1)
                float4 vertex : SV_POSITION;
            };

            float GetWave( float2 uv ) {
                float2 uvsCentered = uv * 2 - 1; 
                float radialDistance = length( uvsCentered );
                float wave = cos( (radialDistance - (_Time.y * _TimeDependent) * _TimeSpeed) * TAU * _Frequency) * 0.5 + 0.5;
                wave *= 1 - (radialDistance * _AmplitudeDecrease);
                return wave;
            }

            v2f vert (appdata v){
                v2f o;

                v.vertex.y = GetWave( v.uv ) * _WaveAmp;
                
                o.vertex = UnityObjectToClipPos(v.vertex);
                o.uv = v.uv;
                UNITY_TRANSFER_FOG(o,o.vertex);
                return o;
            }

            fixed4 frag (v2f i) : SV_Target{
                
                // apply fog
                UNITY_APPLY_FOG(i.fogCoord, col);
                
                return GetWave( i.uv );
            }
            ENDCG
        }
    }
}
