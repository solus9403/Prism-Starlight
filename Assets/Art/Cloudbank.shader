Shader "Aster/Nimbus" {
 Properties { _Cirrus("Density",3D)="white" {} }
 SubShader {
 Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-40" "RenderType"="Transparent"}
 Pass {
 Cull Back ZWrite Off Blend One OneMinusSrcAlpha
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float _CineTime;TEXTURE3D(_Cirrus); SAMPLER(sampler_Cirrus);
 struct Vertex {float4 pos:SV_POSITION;float3 local:TEXCOORD0;float3 world:TEXCOORD1;};
 Vertex vert(float3 p:POSITION){
 Vertex v;v.local=p;v.world=TransformObjectToWorld(p);v.pos=TransformWorldToHClip(v.world);return v;}
 half4 frag(Vertex v):SV_Target{
 float3 dir=normalize(v.local-TransformWorldToObject(_WorldSpaceCameraPos));
 float span=max(0,-2*dot(dir,v.local));
 float3 stepLocal=dir*span*.25;
 float3 delta=TransformObjectToWorldDir(stepLocal,false);
 float3 wind=(_CineTime>0?_CineTime:_Time.y)*float3(.38,0,.126);
 float3 field=(v.world-wind)*float3(.022,.034,.022);
 float trans=1;float3 light=0;
 [unroll] for(int k=0;k<4;k++){
 float3 mid=v.local+(k+.5)*stepLocal;
 float3 uv=field+(k+.5)*delta*float3(.022,.034,.022);
 float2 base=SAMPLE_TEXTURE3D_LOD(_Cirrus,sampler_Cirrus,uv,0).rg;
 float edge=SAMPLE_TEXTURE3D_LOD(_Cirrus,sampler_Cirrus,uv*4.25-.009*wind,0).x;
 float thickness=1-4*dot(mid,mid);
 float mass=smoothstep(.43,.9,base.x+.45*edge+.36*thickness-.36)*saturate(thickness*4);
 float absorb=mass*saturate(span*1.2);
 float sun=saturate(-.136+base.y*.92+mid.y*.97-mid.x*.48+.31*edge);
 float3 tint=lerp(float3(.038,.033,.155),float3(.385,.161,.452),sun);
 tint+=float3(.18,.086,.058)*smoothstep(.67,.91,sun);
 light+=trans*absorb*tint;trans*=1-absorb;}
 return half4(light*.87,(1-trans)*.87);
 }
 ENDHLSL
 }}}
