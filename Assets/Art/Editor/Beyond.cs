using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;

public static partial class Garden {
 static V Reach(int j){
    if(j<4)return P(9,1.81f+.178f*(j+1),31+2*j);
    if(j<10)return P(9+1.32f*Sin((j-4)*PI/5),2.7f+.22f*(j-3),55+(j-4)*2);
    if(j<17)return P(9-1.48f*Sin((j-10)*PI/6),4.24f+.195f*(j-9),77+(j-10)*2);
    return P(22+(j-17)*2,5.8f+.18f*(j-16),102);
 }
 static void Torch(V p,float s){
    Disc(p+U*.13f*s,.28f*s,.13f*s,8,gold,violet);
    Crystal(p+U*.13f*s,U*.85f*s,.22f*s);
    Rod(p+.14f*s*U,p+.68f*s*U,s*.052f,C(0xffd67a,.13f));
    Glow(p+.46f*s*U,s*1.38f);
 }
 static void NightLotus(V p,float h){
    Lotus(p,h);
    Glow(p+U*h*.23f,h*.94f);
    for(int k=0;k<7;k++){
      V v=p+D(tau*k/7)*h*.144f;
      Rod(v,v+h*.27f*U,h*.009f,C(0xffbf75,.13f),3);}
 }
 static void Grove(V p,float r,int count){
    for(int i=0;i<count;i++){
      V a=p+D(F(0,tau))*Sqrt(F())*r;
      if(i%4==0)Flower(a,F(.18f,.45f));else Bud(a,F(.12f,.39f));}
 }
 static void Grotto(){
    Start("08  •  Amethyst crossing");
    V o=P(9,2.7f,46);
    Disc(o,8,.28f,48,C(0xad8bad,.56f),violet);
    Flush("Grotto floor",true);
    Isle(o,8);
    const int sections=16, ribs=14;
    var inside=new V[sections+1,ribs+1];var outside=new V[sections+1,ribs+1];
    for(int i=0;i<=sections;i++){
       float z=(i-8)*.8f;
       float cx=.56f*Sin(z*.71f);
       float width=2.75f+1.39f*Cos(z*.24f);
       for(int j=0;j<=ribs;j++){
          float a=PI*j/ribs;
          V axis=X*Cos(a)+U*Sin(a);
          float f=F(-.46f,.41f);
          V at=o+Z*(z+F(-.31f,.31f))+X*cx-U*.13f;
          inside[i,j]=at+axis*(width+.9f*Sin(a)+f);
          outside[i,j]=at+axis*(width+1.6f+Sin(a)*1.52f+F(-.29f,.46f));}
       if(i<sections)foreach(int side in new[]{-1,1})
         Box(o+Z*(z+.4f)+X*(cx+side*(width+.18f))+U*1.42f,P(1.04f,3.25f,.97f));
    }
    Color Rock()=>Color.Lerp(C(0x443262,.64f),C(0xbe659c,.64f),F(.04f,.91f));
    void Face(V a,V b,V c,V d){T(a,b,c,Rock());T(a,c,d,Rock());}
    for(int i=0;i<sections;i++)for(int j=0;j<ribs;j++){
       Face(inside[i,j],inside[i+1,j],inside[i+1,j+1],inside[i,j+1]);
       Face(outside[i,j],outside[i,j+1],outside[i+1,j+1],outside[i+1,j]);}
    foreach(int k in new[]{0,sections})for(int j=0;j<ribs;j++)
       Face(inside[k,j],inside[k,j+1],outside[k,j+1],outside[k,j]);
    for(int i=0;i<10;i++){
       float s=i%2==0?-1:1;
       V p=o+X*s*F(2.2f,2.72f)+Z*(-5.7f+i*1.24f);
       float h=i==2?2.86f:F(.72f,1.73f);
       Disc(p+U*.19f,.89f,.195f,7,C(0x8e63a7,.64f),violet);
       NightLotus(p+.19f*U,h);Grove(p+.19f*U,.85f,62);
       Box(p+U*.62f,P(1.25f,1.34f,1.22f));}
    for(int i=0;i<7;i++){
       V p=o+Z*(i*1.94f-5.8f);
       for(int s=-1;s<=1;s+=2)Torch(p+X*s*1.42f,.42f);}
    Flush("Amethyst hollow");
 }
 static void Gorge(){
    Start("09  •  Crystal ravine");
    V mid=P(9,4.24f,71);
    Disc(mid,5,.22f,40,tile,violet);
    Flush("Pause island",true);
    Isle(mid,5);
    foreach(int s in new[]{-1,1}){
       V p=mid+s*X*3.1f;
       NightLotus(p,2.23f);Grove(p,1.69f,185);Star(p+Z*s*2.85f,.78f);
       Box(p+U*.66f,P(1.69f,1.42f,1.65f));}
    Ring(mid+U*.01f,1.4f,.035f,light);
    Flush("Star landing");
    for(int s=-1;s<=1;s+=2){
       for(int i=0;i<9;i++){
          V p=P(9+s*(12.7f+F(-1.22f,1.22f)),F(6,15)+3*Sin(i*.73f),54+4.35f*i);
          float r=F(3.4f,4.62f);
          var faces=new V[4,10];
          for(int j=0;j<10;j++){
             V d=D(j*tau/10);
             faces[0,j]=p+d*r*F(.7f,1.13f)+U*F(-1,1.7f);
             faces[1,j]=p+d*r*F(.96f,1.28f)+U*(3-p.y+F(-2,2));
             faces[2,j]=p+d*r*F(.69f,1.12f)-U*(p.y+F(3,6));
             faces[3,j]=p+d*r*.26f-U*(p.y+F(9,16));}
          for(int j=0;j<10;j++){
             T(p+U*3.2f,faces[0,j],faces[0,(j+1)%10],violet);
             for(int k=0;k<3;k++){
               V a=faces[k,j],b=faces[k,(j+1)%10],c=faces[k+1,(j+1)%10],d=faces[k+1,j];
               T(a,b,c,Color.Lerp(C(0x7566bb,.71f),C(0xffb3d5,.71f),F()));
               T(a,c,d,Color.Lerp(C(0x6662ac,.71f),C(0xe8a3ed,.71f),F()));}}
          V ledge=P(9+s*F(7.1f,8.5f),3+F(-3,4.3f),p.z);
          float radius=F(1.86f,2.68f);
          Disc(ledge,radius,.17f,24,violet,white);Isle(ledge,radius);
          Grove(ledge,radius-.17f,102);
          if(i%3==1)Star(ledge,1.34f);else NightLotus(ledge,F(2.35f,4.36f));
          distant=true;Lotus(p+U*1.48f,F(2,6));distant=false;
       }
       Flush(s<0?"West escarpment":"East escarpment");
    }
 }
 static float Hill(float x,float z){
    float a=SmoothStep(0,1,Clamp01((Abs(x)-1.7f)*.29f));
    float b=SmoothStep(0,1,Clamp01((Abs(z)-1.7f)*.36f));
    return 5.8f+a*b*(1.01f+.47f*Sin(x*.49f+z*.39f)+.33f*Cos(z*.75f));
 }
 static void Field(){
    Start("10  •  Meteor meadow");
    V o=P(9,5.8f,102);
    const int n=80;
    V Ground(float dist,int k){
       V d=D(k*tau/n)*dist;
       return P(9+d.x,Hill(d.x,d.z),102+d.z);}
    for(int j=0;j<n;j++){
       T(o,Ground(.5f,j),Ground(.5f,j+1),C(0x8c669e,.58f));
       for(int k=1;k<24;k++){
          V a=Ground(k*.5f,j),b=Ground(k*.5f+.5f,j),c=Ground(k*.5f+.5f,j+1),d=Ground(k*.5f,j+1);
          Q(a,b,c,d,Abs(a.x-9)<1.23f||Abs(a.z-102)<1.23f?tile:C(0x765293,.58f));}
       V l=Ground(12,j),r=Ground(12,j+1);
       Q(l,r,P(r.x,5.7f,r.z),P(l.x,5.7f,l.z),violet);}
    Flush("Rolling starlawn",true);
    Isle(o-U*.1f,12);
    Ring(o+.012f*U,1.59f,.027f,light);
    Ring(o+.013f*U,1.76f,.047f,gold);
    for(int k=0;k<4;k++){
       for(int i=0;i<2300;i++){
          V v=D((k+F())*PI*.5f)*Sqrt(F())*11.8f;
          if(Abs(v.x)<1.33f||Abs(v.z)<1.33f)continue;
          V p=P(9+v.x,Hill(v.x,v.z)-.05f,102+v.z);
          if(i%5==0)Flower(p,F(.18f,.48f));
          else {
            V d=D(i*2.39f);
            V tip=p+d*F(.045f,.155f)+U*F(.19f,.39f);
            V w=V.Cross(U,d)*F(.036f,.079f);
            Color leaf=Color.Lerp(C(0x66459d,.89f),C(0xe69dea,.89f),F());
            V start=p+(tip-p)*.55f;
            Q(p-w*.65f,p+w*.65f,start+w,start-w,leaf);
            Q(start-w,start+w,tip+w*.34f,tip-w*.34f,Color.Lerp(leaf,C(0xda9de7,.89f),.35f));
            T(tip-w*.34f,tip+w*.34f,tip+U*.013f,leaf);
            if(i%4==0)T(tip-X*.017f,tip+U*.058f,tip+X*.017f,C(0xffc8fc,.27f));}
          if(i%23==0){
             V tip=p+U*F(.38f,.61f);
             for(int j=0;j<6;j++){
                V a=D(j*tau/6),b=D((j+.46f)*tau/6);
                V edge=V.Cross(a,U)*.036f;
                V end=tip+a*.124f+U*.103f;
                Q(tip,tip+a*.069f+edge+U*.026f,end,tip+a*.069f-edge+U*.026f,j%2==0?C(0xffafea,.27f):C(0xb291ff,.87f));}
             Rod(tip-U*.15f,tip+U*.08f,.026f,C(0xffc581,.13f),3);}}
       Flush("Wishing flowers "+k);}
    for(int i=0;i<5;i++)foreach(int s in new[]{-1,1})Torch(o+X*s*1.32f+Z*(i*2.15f-9.9f),.48f);
    Star(o+Z*10.3f,.76f);
    Flush("Guide stars");
 }
 static void Orrery(){
    Start("11  •  The celestial dial");
    V p=P(36,6.7f,102);
    Disc(p,7,.28f,48,tile,white);Flush("Dial terrace",true);
    Isle(p,7);
    for(int j=0;j<4;j++)Ring(p+U*.016f,2.91f+j*.98f,.027f,j%2==0?light:gold);
    for(int i=0;i<48;i++){
       V d=D(tau*i/48),b=D(tau*(i+.5f)/48);
       T(p+U*.018f+d*5.75f,p+U*.018f+b*5.75f,p+U*.018f+(b+d)*(i%4==0?2.32f:2.68f),pearl);}
    Flush("Astral compass");
    var baseGroup=group;
    group=Obj("Axis",p+U*2.81f).transform;
    group.gameObject.AddComponent<Orbit>();
    for(int k=0;k<3;k++){
       V last=V.zero;
       for(int j=0;j<=84;j++){
          V q=p+U*2.81f+Quaternion.Euler(60+k*22,50*k,0)*D(j*tau/84)*(2.58f-.25f*k);
          if(j>0)Rod(last,q,.041f,k==1?light:gold);
          if(j%14==0&&j<84)Crystal(q-U*.14f,U*.29f,.098f);
          last=q;}}
    Flush("Solstice");group=baseGroup;
    Disc(p+U*.33f,1.36f,.33f,12,pearl,violet);
 Disc(p+U*.39f,1.21f,.06f,12,pearl,gold);
 Crystal(p+U*.57f,U*3.95f,.73f);
 Rod(p+U*1.49f,p+U*3.24f,.135f,C(0xffd9a4,.13f));
 Glow(p+U*2.62f,4.3f);Box(p+U*2.5f,P(4.4f,5,4.4f));
    for(int i=0;i<8;i++){
       if(i==6)continue;V a=p+D(i*tau/8)*6.32f;Torch(a,.98f);Grove(a,.51f,57);}
    Flush("Armillary rings");
 }
 static void Beyond(){
    R.InitState(416);Grotto();Gorge();Field();Orrery();
    Start("12  •  Outer constellations");
    distant=true;
    for(int i=0;i<22;i++){
       V p=P(9,0,102)+D(i*tau/22)*F(34,56)+U*F(-9,13);
       if(p.z<88&&Abs(p.x-9)<21)continue;
       float r=F(1.9f,5.43f);Isle(p,r);Meadow(p,.69f,r,100);
       if(i%3==0)Star(p,r*.56f);else Lotus(p,r*.92f);}
    Flush("Astral chain");distant=false;
 }
}
