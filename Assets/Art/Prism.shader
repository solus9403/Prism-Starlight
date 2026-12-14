Shader "Aster/Prism" {
Properties {
 _Stone("Alabaster • veins / roughness / gradients",2D)="gray" {}
 _Court("Rotunda",Cube)="" {}
 _Hall("Arcade",Cube)="" {}
  _Sunlit("Sun map",2D)="black" {}
 _Cirrus("Cloud volume",3D)="white" {}
 _Mode("Mode",Float)=0 [Enum(UnityEngine.Rendering.BlendMode)] _Dst("Blend",Float)=0 _Depth("Depth",Float)=1 }
SubShader { Tags {"RenderPipeline"="UniversalPipeline"} Pass {
Cull Off ZWrite [_Depth] Blend One [_Dst]
HLSLPROGRAM
#pragma vertex vert
#pragma fragment frag
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareOpaqueTexture.hlsl"
float _Mode;float _NightClock;float _CineTime;
#define NIGHT_TIME (_CineTime>0?_CineTime:_Time.y)

 float4 _Dawn;
 TEXTURECUBE(_Court); SAMPLER(sampler_Court);
 TEXTURECUBE(_Hall); SAMPLER(sampler_Hall);
 TEXTURE2D(_Stone); SAMPLER(sampler_Stone);
 float3 env(float3 dir,float lod,float z){
   if(z>13) return SAMPLE_TEXTURECUBE_LOD(_Hall,sampler_Hall,dir,lod).rgb;
   return SAMPLE_TEXTURECUBE_LOD(_Court,sampler_Court,dir,lod).rgb;
 }
 float3 sunDir(){return _Dawn.w>.5?normalize(_Dawn.xyz):normalize(float3(-.68,.59,.47));}
 float4 quarry(float3 p,float3 n,out float3 micro){
   float3 an=abs(n);
   float3 t=an.y>max(an.x,an.z)?float3(1,0,0):normalize(float3(n.z,0,-n.x));
   float3 b=cross(n,t);
   float2 uv=float2(dot(p,t),dot(p,b));
   float4 a=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,uv*.354+float2(.173,.02));
   float4 fine=SAMPLE_TEXTURE2D(_Stone,sampler_Stone,float2(uv.y,-uv.x)*1.77);
   micro=t*(a.b-.5)+b*(a.a-.5)+(t*(.5-fine.a)+b*(fine.b-.5))*.37;
   return a*.78+fine*.22;
 }
 
float4 _Visitor;
float3 _Wake;
TEXTURE2D(_Sunlit); SAMPLER(sampler_Sunlit);
TEXTURE3D(_Cirrus);SAMPLER(sampler_Cirrus);
float2 density(float3 q){return SAMPLE_TEXTURE3D_LOD(_Cirrus,sampler_Cirrus,q,0).rg;}
float3 wind(float t){return float3(.38*t,0,.126*t);}

struct V {float4 p:SV_POSITION; float3 w:TEXCOORD0; float4 c:COLOR; float3 n:TEXCOORD1;};
V vert(float3 p:POSITION,float4 c:COLOR,float3 n:NORMAL,float2 uv:TEXCOORD0){
V o; o.w=TransformObjectToWorld(p); o.n=TransformObjectToWorldNormal(n);
if(_Mode==0){
 if((c.a>.84&&c.a<.91)||(c.a>.12&&c.a<.15&&c.g>.7)|| (c.a>.06&&c.a<.1)){
 float t=NIGHT_TIME;
 float gust=sin(t*1.1-p.x*.65-p.z*.27)+.36*sin(t*2.31+p.z*2.24);
 float2 dp=p.xz-_Visitor.xz;
 float2 wake=p.xz-_Wake.xz;
 float2 bend=dp*saturate(1-dot(dp,dp))*.38+wake*saturate(1-dot(wake,wake))*.22*_Visitor.w;
 if(c.a<.1){
 o.w+=float3(gust*.32,sin(t*.74+p.x)*.52,cos(t*.34+p.z)*.28);
 o.w.xz+=bend*2;
 }else{
 float root=p.z>89?5.8:p.z< -20?1.4:p.z>12&&p.x>0?1.81:p.x< -21?.12:-1.2;
 float height=saturate((p.y-root)*3.2);
 o.w.xz+=height*(float2(gust*.041,gust*.014)+bend);
 o.w.y-=height*dot(bend,bend)*1.25;
 }}}
if(_Mode==2) o.w=_WorldSpaceCameraPos+p*510;
if(_Mode==4){
 float scale=length(TransformObjectToWorldDir(float3(1,0,0),false));
 o.w=TransformObjectToWorld(float3(0,0,0))+mul((float3x3)UNITY_MATRIX_I_V,float3(p.xy*scale,.13));}
if(_Mode==3){
 float3 origin=TransformObjectToWorld(float3(0,0,0));
 float3 away=origin-_Visitor.xyz-float3(0,1,0);
 o.w+=away*saturate(1-dot(away,away)*.12)*.71;
 o.w+=float3(sin(NIGHT_TIME*.31+origin.z)*.55,sin(NIGHT_TIME*.65+origin.x)*.51,cos(NIGHT_TIME*.28+origin.x)*.31);}
o.c=c;
if(_Mode==6){
 float3 ray=normalize(_WorldSpaceCameraPos-o.w);
 float3 H=normalize(sunDir()+ray);
 float glint=pow(saturate(dot(H,o.n)),105);
 float2 q=uv*(.44+glint*.51);
 o.w+=mul((float3x3)UNITY_MATRIX_I_V,float3(q,.033));
 o.c=float4(.5+uv*.5,glint,1);}
if(_Mode==5){
 float phase=dot(p,float3(1.542,8.87,5.14));
 float2 gap=p.xz-_Visitor.xz;
 float touch=saturate(1-dot(gap,gap)*.39);
 float t=NIGHT_TIME;
 o.w.xz+=float2(sin(phase+t*.91),cos(phase+t*.67))*.28+gap*touch*.81;
 o.w.y+=.29*sin(phase+t*.74)+(.21+_Visitor.w*.81)*touch;
 o.w+=mul((float3x3)UNITY_MATRIX_I_V,float3(uv,0));
 o.c=float4(.5+.5*uv/abs(uv.x),saturate(.52+.51*sin(phase+t*1.65)+touch),1);}
o.p=TransformWorldToHClip(o.w);if(_Mode==4)o.c.xy=p.xy+.5;return o;}
float hash2(float2 p){float3 q=frac(p.xyx*.1031);q+=dot(q,q.yzx+33.33);return frac((q.x+q.y)*q.z);}
float noise2(float2 p){float2 a=floor(p), b=frac(p);b=b*b*(3-2*b);return lerp(lerp(hash2(a),hash2(a+float2(1,0)),b.x),lerp(hash2(a+float2(0,1)),hash2(a+1),b.x),b.y);}
float cloud(float2 p){float r=0,k=.53;for(int i=0;i<6;i++){r+=noise2(p)*k;p=mul(float2x2(1.7,1.1,-1.1,1.7),p);k*=.5;}return r;}
float3 film(float a){return .5+.5*cos(a+float3(0,2.1,4.2));}
float starfield(float2 uv,float freq,float probability){
 float2 coord=uv*freq;
 float2 cell=floor(coord);
 float2 delta=frac(coord)-.15-.7*float2(hash2(cell+12.73),hash2(cell+64.18));
 float h=hash2(cell);
 float radius=length(delta);
 float baseWidth=clamp(freq*.00056,.015,.088);
 float footprint=max(length(ddx(coord)),length(ddy(coord)));
 float pixel=min(.14,sqrt(baseWidth*baseWidth+.22*footprint*footprint));
 float power=pow(hash2(cell+2.41),6);
 float glow=exp(-radius*radius/(pixel*pixel*(.48+power)));
 float spikes=exp(-min(abs(delta.x),abs(delta.y))*116-radius*18);
 return step(1-probability,h)*(.44+.31*sin(_NightClock*(.56+h)+h*812))*(glow*(.6+power*5.3)*baseWidth/pixel+spikes*power*2.9);}
float3 aurora(float3 d,float t,float level,float phase,float3 c){
 float az=atan2(d.x,d.z);
 float edge=level+.105*sin(az*3+t*.066+phase)+.033*sin(az*7+phase-t*.12)+.017*sin(az*13+t*.078);
 float bend=d.y-edge;
 float2 q=float2(sin(az+.48*bend)*5.1+phase,cos(az+.48*bend)*5.1);
 float w=noise2(q+t*.073)+.45*noise2(q*3.9-t*.051);
 bend+=.068*(w-.63)+.016*(noise2(q*12+t*.11)-.5);
 float altitude=max(0,bend);
 float gauze=noise2(q*18+float2(t*.14,altitude*1.6));
 float strands=.38+.57*gauze+.16*noise2(q*61);
 float mist=density(d*float3(.88,3.6,.88)+float3(t*.003,phase,w*.29)).r;
 float lace=bend+.046*(mist-.5)+.011*sin(az*21+phase+w*9+t*.13);
 float sheet=smoothstep(-.02,.016,bend)*exp(-altitude*12)*strands;
 float rim=exp(-abs(lace)*67)*(.24+.59*w);
 rim+=.31*exp(-abs(lace+.024*(mist+.2))*142)+.2*exp(-abs(lace-.039*w)*103);
 float3 color=lerp(c,float3(.34,.119,.66),saturate(altitude*6.8));
 return color*(.36*sheet+.68*rim)*(.28+.84*noise2(q*.52+t*.035));}
float4 frag(V i):SV_Target{
if(_Mode==6){
 float2 s=abs(i.c.xy*2-1);
 float r=length(s);
 float crossLight=exp(-s.x*90-s.y*5)+exp(-s.y*95-s.x*6);
 float hot=pow(saturate(1-r),9);
 return half4((crossLight*1.24+hot*2.12)*i.c.z*float3(1,.798,.53),1);}
if(_Mode==5){
 float2 q=i.c.xy*2-1;
 float r=dot(q,q);
 return half4(float3(1,.64,.29)*i.c.z*(exp(-r*6)*.58+exp(-r*91)*6),1);}
float3 v=i.w-_WorldSpaceCameraPos,d=normalize(v),n=normalize(i.n);
float3 haze=float3(.36,.313,.694);
float sun=max(0,dot(d,sunDir()));
if(_Mode==2){
float t=_NightClock;
 float3 origin=_WorldSpaceCameraPos;
 float3 air=wind(t);
 float h=max(0,d.y);
 float3 sky=lerp(float3(.009,.011,.064),float3(.151,.135,.483),exp(-h*4.1));
 sky+=float3(.486,.182,.246)*exp(-h*14.2);
 float3 farP=(origin+156*d-air)*float3(.006,.02,.006);
 float2 high=density(farP);
 float filament=density(farP*2.43+high.x*.37).x;
 float cloudBand=smoothstep(.42,.77,filament*.37+high.x*.63);
 sky+=float3(.51,.19,.174)*cloudBand*exp(-h*11.3);
 sky+=float3(.024,.014,.051)*cloudBand*(1-smoothstep(.17,.69,h));
 float2 dome=d.xz/(1+abs(d.y));
 // Tilted dust lane, locked to the celestial sphere.
 float latitude=dot(d,normalize(float3(-.36,1,-.67)));
 float3 dust=d*float3(1.17,1.62,1.17);
 float veil=density(dust).r;
 float wisps=density(3.71*dust+veil*.62).r;
 float grain=density(10.9*dust+wisps*.32).r;
 float band=exp(-abs(latitude+.28*(veil-.5)+.064*(wisps-.5))*6.8)*smoothstep(.09,.4,h);
 float gas=smoothstep(.32,.76,.46*veil+.36*wisps+.18*grain);
 sky+=lerp(float3(.019,.046,.11),float3(.115,.035,.145),wisps)*band*(.12+gas);
 sky+=float3(.032,.084,.105)*band*pow(gas,4)*grain;
 float stars=starfield(dome,67,.185)+starfield(dome+3.16,164,.13)*(.35+band*.65);
 sky+=float3(1,.791,1.21)*stars*smoothstep(.017,.22,d.y);
 float3 ribbons=aurora(d,t,.21,.06,float3(.037,.46,.54))+aurora(d,t,.31,1.8,float3(.272,.069,.486))+
 aurora(d,t,.152,3.68,float3(.571,.122,.327))*.58;
 sky+=ribbons*smoothstep(.012,.078,d.y)*(1-smoothstep(.64,.91,d.y));
 if(d.y<.012){
   float3 q=(origin+d*min(185,(origin.y+10.5)/max(.05,-d.y))-air)*float3(.012,.025,.012);
   float2 lower=density(q);
   float2 middle=density(q*2.16+lower.x*.21);
   float2 edges=density(q*5.6+.12*middle.x);
   float m=lower.x*.58+middle.x*.29+edges.x*.13;
   float shade=saturate(-.27+lower.y*.71+middle.y*.33+edges.y*.17+.49*smoothstep(.32,.68,m));
   float3 bank=lerp(float3(.043,.034,.174),float3(.381,.199,.463),shade);
   bank+=float3(.139,.061,.087)*smoothstep(.5,.71,m);
   sky=lerp(sky,bank,smoothstep(.0,.21,-d.y)*.94);}
 return float4(sky,1);}
if(_Mode==4){
 float2 q=i.c.xy-.5;
 float r=length(q)*2;
 float strength=pow(saturate(1-r),4)*.29+2.4*exp(-r*19)+.17*exp(-abs(q.x)*96-abs(q.y)*10);
 return float4(float3(1,.38,.065)*strength*(1+.13*sin(NIGHT_TIME*3+i.w.x)+.81*saturate(1-length(i.w.xz-_Visitor.xz)*.32)),1);}
if(_Mode==3){float a=pow(1-saturate(abs(dot(n,-d))),2);float h=pow(saturate(dot(n,normalize(-d+float3(-.65,.68,0)))),65);
return float4((.2+film(a*8+n.y*4+NIGHT_TIME*.5))*(.019+.32*a)+h*.75,1);}
float3 c=i.c.rgb;
float t=i.c.a;
float3 p=i.w;
float3 rainbow=film(dot(n,float3(6,4,5))+dot(p,float3(1.4,.87,.6))+dot(d,n)*7);
float fog=saturate(1-exp(-.009*max(0,length(v)-9)-max(0,-p.y-2)*.07));
float3 key=sunDir();
float fres=pow(1-saturate(abs(dot(n,d))),3);
if(_Mode==1){
 float2 screen=GetNormalizedScreenSpaceUV(i.p);
 float3 face=dot(n,d)>0?-n:n;
 float2 bend=mul((float3x3)UNITY_MATRIX_V,face).xy;
 float2 uv=screen+bend*.026/(1+.032*length(v));
 float3 behind=SampleSceneColor(uv);
 behind.rb+=.023*bend.xy;
 float2 field=p.xz+p.y*float2(.53,1.24);
 float f=noise2(field*2+noise2(field*3.3));
 float caustic=pow(saturate(1-abs(f-.52)*7),4);
 float3 tint=film(dot(face,d)*5+dot(face,float3(1,4,6))+f*3.7+sin(NIGHT_TIME*.33)*.24);
 float3 mirrored=reflect(d,face);
 float alignment=saturate(dot(mirrored,key));
 float shine=pow(alignment,32)*.54+pow(alignment,330)*4.2;
 float3 scenery=env(mirrored,.85+f*1.2,p.z);
 float3 flash=float3(1,.82,.51)*pow(alignment,108)*2.45;
 float backlight=pow(saturate(dot(d,key)),13);
 flash+=float3(1,.724,.48)*(.49+fres)*backlight;
 float facetGlint=pow(saturate(dot(mirrored,normalize(float3(-key.x,key.y,-key.z)))),121);
 flash+=float3(.74,.81,1.0)*facetGlint*1.85;
 float3 jewel=behind*float3(.5,.46,.72)+float3(.032,.009,.086)+(.157*tint+.07*rainbow);
 jewel+=float3(1,.72,.51)*(shine*1.23+.32*fres+.39*caustic)+.17*tint*fres;
 float facets=pow(abs(sin(f*9.4+dot(n,float3(1,2,3)))),6);
 jewel+=float3(.39,.18,.05)*facets+.11*film(11*f+dot(p,face));
 jewel*=float3(.73,.67,.84);
 jewel+=float3(.34,.139,.04)*pow(saturate(caustic),3);
 float nearby=saturate(1-distance(p.xz,_Visitor.xz)*.42);
 jewel+=float3(.33,.165,.041)*nearby*(.44+caustic);
 jewel=lerp(jewel,scenery*(.79+.32*tint),.12+.58*fres)+flash;
 jewel+=float3(1,.81,.59)*pow(saturate(dot(mirrored,normalize(float3(.53,.33,-.74)))),110)*.79;
 float cavern=step(38,p.z)*step(p.z,54)*step(abs(p.x-9),7);
 jewel+=float3(.46,.086,.21)*cavern*(.47+caustic+.25*fres);
 jewel+=float3(.097,.033,.148)*step(53,p.z);
 float alpha=.61+.29*fres;
 return float4(lerp(jewel,haze*haze,fog)*alpha,alpha);}
if(t>.74&&t<.79){
 float2 stepPos=p.xz-_Visitor.xz;
 float ripple=saturate(1-dot(stepPos,stepPos)*.54);
 c+=float3(.33,.25,.09)*ripple*(.58+.36*cos(length(stepPos)*11-NIGHT_TIME*5));
 }
if(t>.7&&t<.79){
 float2 q=p.xz*1.5+p.y;
 float lightBand=noise2(q+noise2(q*1.85));
 rainbow=lerp(float3(.72,.48,.69),film(3.2*lightBand+dot(n,d)*3+p.y*.95),.54);
 c+=.08*rainbow-.04+.11*pow(abs(sin(7*lightBand)),8);}
float3 shade=float3(.73,.71,.87);
 float3 worldHighlight=0;
 bool stone=(t>.94||(t>.35&&t<.55));
 bool metal=t<.045;
 bool opal=t>.74&&t<.79;
 if(stone||metal||opal){
 float3 normal=dot(n,d)>0?-n:n;
 float3 original=c;
 float3 grad;
 float4 map=quarry(p,normal,grad);
 float rough=saturate(map.g);
 float3 perturbed=normalize(normal-grad*(metal?.16:opal?.092:.32));
 float3 reflected=reflect(d,perturbed);
 float ndotv=saturate(dot(perturbed,-d));
 float rim=pow(1-ndotv,4);
 float align=saturate(dot(reflected,key));
 float3 sampleEnv=env(reflected,metal?.65+rough*2:opal?1.2:1.6+rough*3,p.z);
 float3 warm=float3(1,.761,.481);
 if(stone){
   float vein=smoothstep(.48,.86,rough);
   float milk=smoothstep(.58,.84,map.r);
   float band=map.r-.51;
   c*=float3(.955,.929,.995);
   c+=float3(.35,.318,.283)*band;
   c-=float3(.087,.107,.054)*vein;
   c+=float3(.14,.12,.098)*milk;
   c+=float3(.118,.084,.042)*smoothstep(.76,.89,rough);
   if(t<.55)c=lerp(original,c,.54);
   c*=.879+.228*saturate(dot(normal,key));
   float diffuseEdge=dot(perturbed,key);
   c+=float3(.054,.029,.013)*saturate(diffuseEdge);
   
   worldHighlight=sampleEnv*(.052+.338*rim)*(1-.56*rough);
   worldHighlight+=warm*(.49*pow(align,27)+1.6*pow(align,164))*(1-rough*.82);
 }else if(metal){
   float gold=step(.18,c.r-c.b);
   float3 hue=lerp(float3(1,.936,.854),float3(1,.734,.383),gold);
   c*=.43+.11*map.r;
   float strip=pow(saturate(1-abs(reflected.y-key.y*.51)),14);
   float bevel=pow(saturate(dot(normal,normalize(key-d))),86);
   
   worldHighlight=hue*(sampleEnv*(.49+.48*rim)+.046+pow(align,42)*1.4+pow(align,264)*4.6+strip*.48+bevel*.9);
   worldHighlight+=hue*pow(saturate(dot(reflected,normalize(float3(.36,.28,-.89)))),46)*.85;
 }else{
   worldHighlight=.19*sampleEnv+warm*(pow(align,52)*1.65+.31*rim);
 }
 }
float ndl=saturate(dot(n,key)*.5+.5);
if(t>.92){
 float veins=noise2(p.xz*5+p.y*3+noise2(p.xy*6));
 c*=shade+float3(.24,.23,.13)*ndl;
 c+=.037*rainbow+.045*(veins-.5)+.06*fres;}
else if(t>.82){
 c*=.87+ndl*.33;
 float root=p.z>89?5.8:p.z< -20?1.4:p.z>12&&p.x>0?1.81:p.x< -21?.12:-1.2;
 c*=.77+.37*saturate((p.y-root)*2.85);
 if(t<.88)c+=float3(.16,.097,.11)*fres;}
else if(t>.6)c=c*float3(.74,.72,.89)+.16*(rainbow-.45)+.13*pow(abs(dot(d,n)),8)+.025*sin(p.y*4+p.x);
else if(t>.3){
 float2 cell=p.xz/1.42;cell.x+=floor(cell.y)*.5;
 float2 u=abs(frac(cell)-.5);
 float grain=noise2(p.xz*8+noise2(p.xz*4));
 float marble=pow(saturate(1-abs(grain-.56)*5),4);
 float limit=max(u.x,u.y);
 float aa=max(.0007,fwidth(limit));
 float seam=smoothstep(.496-aa,.497+aa,limit)*saturate(.012/aa);
 float trim=(1-smoothstep(.001,.002+aa,abs(limit-.475)))*saturate(.008/aa);
 float2 corner=.475-u;
 float knot=1-smoothstep(.001,.003+aa,abs(corner.x+corner.y-.067));
 trim+=knot*step(0,min(corner.x,corner.y))*saturate(.007/aa);
 float diamond=abs(corner.x-.037)+abs(corner.y-.037);
 trim+=saturate(1-smoothstep(.012,.014+aa,diamond))*saturate(.012/aa);
 c+=float3(.114,.058,-.027)*trim;
 worldHighlight+=float3(.135,.076,.022)*trim;
 
 c=c*float3(.86,.83,.94)+.047*rainbow+.038*(grain-.5)+.029*marble-.19*seam+.051*(hash2(floor(cell))-.5);
 float3 refl=reflect(d,float3(0,1,0));
 float spec=pow(saturate(dot(refl,key)),19);
 c+=float3(1,.67,.36)*spec*(.24+.17*grain);
 }
else if(t>.16)c*=1.10+.105*sin(NIGHT_TIME*2+p.x*4+p.z);
else if(t>.11)return float4(float3(6.2,2.47,.54)*(.88+.1*sin(NIGHT_TIME*2.4+p.x*4)),1);
else if(t>.06)return float4(float3(3,1.8,1)*pow(.5+.5*sin(p.x*4+NIGHT_TIME*1.86),3)+.58,1);
else {
 float specular=pow(saturate(dot(reflect(d,n),key)),12);
 c*=.63+.39*ndl+.25*fres;
 c+=float3(1,.78,.57)*(.35*specular+.19*pow(saturate(abs(n.y)),4));
 }
if(t>.3 && t<.6){
 float2 mapUV=(p.xz+float2(.72,-.49)*p.y+float2(44,45))*(12.0/1024);
 float2 occ=SAMPLE_TEXTURE2D_LOD(_Sunlit,sampler_Sunlit,mapUV,1.04).rg;
 c-=occ.x*float3(.125,.123,.069);
 c-=occ.y*float3(.059,.067,.02);
 c+=occ.y*.06*film(noise2(p.xz*1.4+NIGHT_TIME*.06)*14+dot(p.xz,float2(2,1)));
 float2 foot=p.xz-_Visitor.xz;
 c-=float3(.16,.145,.087)*exp(-dot(foot,foot)*3)*saturate(1-abs(p.y-_Visitor.y));
 float2 entry=float2(abs(p.x+3)-1.46,p.z+31.6);
 float radius=length(entry);
 c-=float3(.25,.26,.145)*exp(-radius*radius*7);
 c+=float3(.48,.255,.061)*exp(-dot(entry*float2(3.7,1.24),entry*float2(3.7,1.24)))*(.36+noise2(p.xz*8));
 float2 bed=float2(abs(p.x+3)-1.78,p.z+30.35);
 c-=float3(.21,.29,.14)*(1-smoothstep(.55,1.1,length(bed)));
 float2 loc=p.xz;
 float angle=atan2(loc.x,loc.y);
 float snap=(floor(angle/0.62831853)+.5)*.62831853;
 float dist=length(loc-float2(sin(snap),cos(snap))*4.55);
 float lamp=length(loc-float2(sin(snap),cos(snap))*3.87);
 c+=float3(.37,.21,.067)*exp(-lamp*lamp*1.44);
 c-=float3(.19,.195,.114)*exp(-dist*dist*3.2);
 float2 shadow=loc-float2(sin(snap),cos(snap))*4.55;
 float axis=clamp(dot(shadow,float2(.74,-.67)),0,2.34);
 float penumbra=length(shadow-axis*float2(.74,-.67));
 c-=float3(.041,.056,.021)*(1-smoothstep(.05,.38+.18*axis,penumbra));
 float2 gardenColumn=float2(abs(frac((p.x-3)/2.4+.5)-.5)*2.4,min(abs(p.z-19),abs(p.z-24)));
 c-=float3(.25,.27,.145)*exp(-dot(gardenColumn,gardenColumn)*2.1)*step(2.41,p.x)*step(p.x,15.59);
 float g=dot(p.xz,float2(.55,.84));
 c+=float3(.085,.051,.019)*pow(saturate(1-abs(sin(g*3+noise2(p.xz*4)+NIGHT_TIME*.14))),4);
 c-=float3(.105,.115,.065)*(1-smoothstep(3.6,6.4,length(p.xz-float2(1,-.52))));
 c-=float3(.04,.045,.019)*(1-smoothstep(2.3,3.6,abs(p.z-21.5)))*(1-smoothstep(5,7,abs(p.x-9)));
 }
 if(t>.32){
 float shadeCloud=density((p-wind(NIGHT_TIME)+float3(-6,14,5))*float3(.016,.036,.016)).x;
 c*=lerp(float3(1.04,1.02,1.01),float3(.793,.8,.92),smoothstep(.39,.73,shadeCloud));}
 float3 base=pow(max(c,0),2.2);
 float3 night=base*float3(.223,.213,.528);
 float3 gleam=worldHighlight*float3(.94,.778,1.09);
 if(t<.05)night=base*float3(.65,.45,.48);
 if(t>.16&&t<.26)night=base*float3(1.52,.891,1.39);
 if(t>.74&&t<.8)night=base*float3(.6,.44,.96)+float3(.059,.048,.123);
 if(t>.84&&t<.9)night*=t<.88?float3(1.73,1.41,1.45):float3(.68,.65,.82);
 float2 floorPt=p.xz;
 float2 a=float2(abs(floorPt.x+3)-1.46,floorPt.y+31.6);
 float warm=exp(-dot(a,a)*.81);
 float2 g=float2(frac((p.x-4.2)/2.4+.5)*2.4-1.2,min(abs(p.z-19),abs(p.z-24)));
 warm+=exp(-dot(g,g)*.73)*step(3,p.x)*step(p.x,15);
 warm+=exp(-pow(abs(length(floorPt)-3.83)*1.25,2))*.72;
 night+=warm*float3(.52,.184,.075)*(.48+.52*base);
 if(p.z>34&&p.z<55&&abs(p.x-9)<9){
   float2 local=p.xz-float2(9,46);
   float cavity=1-smoothstep(3.8,7.81,abs(local.y));
   float2 pool=local-float2(-2.3,-3.22);
   float cores=exp(-dot(pool,pool)*.27);
   float prismLine=pow(saturate(1-abs(sin(p.x*.85+p.z*.33+noise2(floorPt*1.7)*.69))),3);
   night*=lerp(1,.37,cavity);
   float mineral=noise2(p.xy*.95+noise2(p.zy*1.7));
   night+=float3(.028,.009,.044)*mineral+.025*rainbow*pow(saturate(1-abs(mineral-.46)*6),3);
   night+=float3(.68,.102,.24)*cores*max(.29,1-abs(p.y-3)*.29);
   night+=float3(.163,.036,.112)*exp(-abs(abs(local.x)-2.34))*saturate(1-(p.y-2.7)*.37);
   night+=film(p.x*3.9+p.z*.2)*prismLine*.21*saturate(1-abs(p.y-2.7));
   night+=float3(.224,.061,.117)*smoothstep(3.5,7.3,abs(local.y))*saturate(1-abs(p.y-3)*.33);
 }
 if(p.z>54&&p.z<90&&t>.69&&t<.74){
   float seam=pow(saturate(1-abs(sin(p.x*.8+p.y*.19+p.z*.29+noise2(p.zy*.31)*.55))),4);
   night+=float3(.079,.042,.127)+rainbow*seam*.375;
   night*=.43+.62*ndl;night+=float3(.09,.062,.21)*saturate(1-abs(p.y+2)*.115);}
 if(p.z>89&&p.z<115&&p.x<21){
  if(t>.54&&t<.6)night=base*float3(.138,.085,.29);
  if(t>.82&&t<.91)night*=float3(.76,.68,.92);
  if(t>.25&&t<.295)night=base*float3(1.9,1.32,1.87);
  if(t>.81&&t<.835)night=base*float3(.28,.168,.41);
 }
 fog=saturate(1-exp(-.011*max(0,length(v)-8)-max(0,-p.y-2)*.088));
 return float4(lerp(night+gleam,haze*haze,fog),1);}
ENDHLSL
}}}
