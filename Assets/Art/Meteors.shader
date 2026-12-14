Shader "Aster/Perseids" {
 SubShader {Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Transparent-80"}
 Pass {ZWrite Off Cull Off Blend One One
 HLSLPROGRAM
 #pragma vertex vert
 #pragma fragment frag
 #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
 float4 _Perseids;
 float _NightClock;
 struct V{float4 pos:SV_POSITION;float4 q:TEXCOORD0;};
 V vert(float3 p:POSITION,float2 uv:TEXCOORD0){
  float t=_NightClock;
  float id=p.x, sector=floor(id/6), k=id-sector*6;
  float time=t-_Perseids.x;
  bool singleStar=_Perseids.w>1.5;
  if(_Perseids.w<.5 || time<p.y || time>p.y+2.58 || (singleStar && id>.5)){
    V hidden;hidden.pos=float4(2,2,2,1);hidden.q=0;return hidden;
  }
  float az=_Perseids.y+sector*1.570796;
  float3 forward=float3(sin(az),0,cos(az));
  float3 right=float3(cos(az),0,-sin(az));
  float age=(time-p.y)/(2.38+.19*sin(id*5));
  float slope=.36+.04*sin(k*6.42);
  float x=.96-1.96*age+.25*sin(k*4.32);
  float y=p.z+_Perseids.z+x*slope;
  float big=k==0?1.0:.37+.24*frac(k*.74);
  float len=.69*big;
  float2 xy=float2(lerp(-.053,len,uv.x),uv.y*.055)*float2(1,big);
  float3 ray=forward+right*(x+xy.x-xy.y*slope)+float3(0,y+xy.x*slope+xy.y,0);
  V o;o.pos=TransformWorldToHClip(_WorldSpaceCameraPos+normalize(ray)*188);
  o.q=float4(xy/float2(len,.055*big),smoothstep(0,.16,age)*(1-smoothstep(.79,1,age)),big);return o;
 }
 half4 frag(V i):SV_Target{
  float u=i.q.x,y=i.q.y;
  float x=saturate(u),tail=smoothstep(-.004,.005,u)*pow(1-x,2.1);
  float r=length(float2(u*11.27,y));
  float filament=y+.049*sin(31*x)*x;
  float w=.051+x*.43;
  float3 c=lerp(float3(1,.53,.32),float3(.39,.19,1),smoothstep(0,.47,x))*exp(-abs(filament)/w)*2.3;
  c+=float3(.21,.93,1)*exp(-abs(filament-.37*x)/.041);
  c+=float3(1,.29,.72)*exp(-abs(filament+.36*x)/.046);
  float ribbon=y+sin(36*x+5*y)*.135*x;
  c+=float3(1,.62,.41)*exp(-abs(ribbon+.061*sin(12*x)+.18*x)*35)*1.24;
  c+=float3(.48,.39,1.3)*exp(-abs(ribbon-.071*sin(22*x)-.47*x)*43);
  float2 st=float2(x*143,y*9);
  float2 cell=floor(st);
  float rand=frac(sin(dot(cell,float2(13.33,73.91)))*4385.06);
  c+=step(.86,rand)*exp(-length(frac(st)-.5)*7)*exp(-abs(y)*3)*float3(1.7,.76,2.3);
  c=c*tail+float3(1,.52,.31)*(exp(-r*6)*2+exp(-r*32)*16+
     2.2*exp(-abs(y)*54-abs(u)*41)+2.4*exp(-abs(u)*498-abs(y)*4));
  return half4(c*i.q.z*(.51+.52*i.q.w),1);
 }
 ENDHLSL
 }}}
