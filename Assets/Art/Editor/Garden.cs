using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.Collections.Generic;
using static UnityEngine.Mathf;
using V=UnityEngine.Vector3;
using R=UnityEngine.Random;
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static partial class Garden {
 static V U=V.up, X=V.right,Z=V.forward;
 static V P(float x,float y,float z)=>new V(x,y,z);
 static V D(float a)=>P(Sin(a),0,Cos(a));
 const float tau=2*PI;
 static float F(float a=0,float b=1)=>R.Range(a,b);
 static Color C(int h,float t=1)=>new Color((h>>16)/255f,((h>>8)&255)/255f,(h&255)/255f,t);
 static Color pearl=C(0xffedda,0),violet=C(0xb69bdc),white=C(0xe7d4f5),tile=C(0xe1c9e4,.5f),glass=C(0xe2c4e6,.75f),light=C(0xffefdd,.2f);
 static List<V> vs=new();static List<Color> cs=new();static List<int> ids=new();
 static Inlay penumbra; static List<Pendant> hangingLights=new(); static bool distant; static Material halo,prism;static Transform group;static Material mat;static string folder="Assets/Isles/";
 static GameObject Obj(string s,V p){var g=new GameObject(s);g.transform.SetParent(group);g.transform.position=p;return g;}
 static void Start(string s){group=null;group=Obj(s,V.zero).transform;}
 static void T(V a,V b,V c,Color col){int i=vs.Count;vs.Add(a);vs.Add(b);vs.Add(c);for(int j=0;j<3;j++){cs.Add(col);ids.Add(i+j);}}
 static void Q(V a,V b,V c,V d,Color col){T(a,b,c,col);T(a,c,d,col);}
 static void Flush(string name,bool solid=false){
 if(!solid&&!distant&&group.name[0]=='0'&&name!="Distant islets")penumbra.Stamp(vs,cs);
 var m=new Mesh{name=name,indexFormat=UnityEngine.Rendering.IndexFormat.UInt32};
 m.SetVertices(vs);m.SetColors(cs);var baseIds=new List<int>();var refractive=new List<int>();
 for(int i=0;i<ids.Count;i+=3){
 var bucket=!solid && cs[i].a==.75f?refractive:baseIds;
 bucket.Add(i);bucket.Add(i+1);bucket.Add(i+2);}
 m.subMeshCount=solid?1:2;m.SetTriangles(baseIds,0);if(!solid)m.SetTriangles(refractive,1);m.RecalculateNormals();m.RecalculateBounds();
 AssetDatabase.CreateAsset(m,folder+name+".asset");
 var g=Obj(name,V.zero);g.AddComponent<MeshFilter>().sharedMesh=m;g.AddComponent<MeshRenderer>().sharedMaterials=solid?new[]{mat}:new[]{mat,prism};
 if(solid)g.AddComponent<MeshCollider>().sharedMesh=m;
 else m.bounds=new Bounds(m.bounds.center,m.bounds.size+V.one*1.5f);
 vs.Clear();cs.Clear();ids.Clear();}
 static void Box(V p,V size,float a=0){var g=Obj("Boundary",p);g.transform.rotation=Quaternion.Euler(0,a*Rad2Deg,0);g.AddComponent<BoxCollider>().size=size;}
 static void Disc(V p,float r,float height,int count,Color top,Color side,float offset=0){
 for(int i=0;i<count;i++){V a=p+D(offset+i*tau/count)*r,b=p+D(offset+(i+1)*tau/count)*r;
 T(p,a,b,top);Q(a,b,b-U*height,a-U*height,side);T(p-U*height,b-U*height,a-U*height,side);}}
 static void Ring(V p,float r,float w,Color c,int count=96){
 for(int i=0;i<count;i++){V a=D(i*tau/count),b=D((i+1)*tau/count);Q(p+a*r,p+b*r,p+b*(r-w),p+a*(r-w),c);}}
 static void Rod(V a,V b,float w,Color c,int k=5){
 var q=Quaternion.FromToRotation(U,(b-a).normalized);
 for(int j=0;j<k;j++){V x=q*D(j*tau/k)*w,y=q*D((j+1)*tau/k)*w;Q(a+x,b+x,b+y,a+y,c);T(b,b+y,b+x,c);}}
 static void Crystal(V a,V axis,float w){
 var q=Quaternion.FromToRotation(U,axis.normalized);V b=a+axis*.68f;
 for(int j=0;j<6;j++){V x=q*D(j*tau/6)*w,y=q*D((j+1)*tau/6)*w;
 T(a+x*.42f,b+x,b+y,glass);T(a+x*.42f,b+y,a+y*.42f,C(0xd6b2e9,.75f));T(b+x,a+axis,b+y,glass);
 if(distant)continue;
 Rod(b+x,a+axis,w*.012f,pearl,3);
 Rod(a+x*.42f,b+x,w*.006f,pearl,3);}}
 static void Lotus(V p,float h){
 for(int i=0;i<(distant?0:8);i++){V a=p+D(i*2.4f)*h*.19f;
 Rod(a,a+U*(.12f+.16f*Sin(i)*Sin(i))*h,.015f*h,C(0xffab62,.13f),4);}
 int petals=distant?7:10;
 for(int j=0;j<petals;j++){
 float f=j==0?0:j<=4?.46f:.86f;
 V axis=D(j*2.4f);V root=p+axis*f*h*.215f;
 Crystal(root,(U*(1-f*.73f)+axis*f*.62f)*h,h*(.124f-f*.049f));}}
 static void Isle(V p,float r){
 const int sides=32;
 if(distant)Disc(p,r,.14f,sides,C(0x9584c2),violet);
 V Belt(int j,int ring){
 float a=tau*(j%sides)/sides;
 float wave=Sin(a*7+.7f)+.5f*Cos(11*a);
 if(ring==0)return p+D(a)*r;
 if(ring==1)return p+D(a+.034f)*r*(.916f+.026f*wave)-U*r*(.121f+.043f*wave);
 if(ring==2)return p+D(a+.06f)*r*(.58f+.086f*wave)-U*r*(.31f-.068f*wave);
 return p+D(a)*r*.17f-U*r*(.62f+.063f*wave);}
 for(int j=0;j<sides;j++){
 for(int k=0;k<3;k++){
 V a=Belt(j,k),b=Belt(j+1,k),c=Belt(j+1,k+1),d=Belt(j,k+1);
 T(a,b,c,Color.Lerp(C(0x9078c1,.71f),C(0xffcedd,.71f),F(.12f,.81f)));
 T(a,c,d,Color.Lerp(C(0x685bab,.71f),C(0xe3aff5,.71f),F(.19f,.81f)));}
 T(Belt(j,3),Belt(j+1,3),p-U*r*.85f,violet);}
 }
 static void Bud(V p,float h){
 V tip=p+h*(U+D(F(0,tau))*.32f);float w=h*.39f;
 Color c=Color.Lerp(C(0x9955d4),C(0xffbcff),F());
 T(p-X*w,p+X*w,tip,c);T(p-Z*w,p+Z*w,tip,light);
 }
 static void Flower(V p,float h){
 float a=F(0,tau);
 V tip=p+(U+D(a)*.32f)*h*1.14f;
 Color purple=Color.Lerp(C(0x6753af,.89f),C(0xce8edf,.89f),F());
 for(int k=0;k<3;k++){
 V d=D(a+2.4f*k),w=V.Cross(d,U)*h*.084f;
 V b=p+(d*.31f+U*.32f)*h,t=p+(d*.54f+U*F(.49f,.92f))*h;
 V ridge=b+U*h*.16f;
 T(p,b+w,t,purple);T(p,t,b-w,Color.Lerp(purple,C(0xd591ff,.89f),.37f));}
 if(F()>.38f)return;
 V right=D(a+PI*.5f)*.008f;
 Q(p-right,p+right,tip+right,tip-right,C(0x9160b2,.89f));
 float r=F(.044f,.086f);
 for(int k=0;k<5;k++){
 V d=D(a+tau*k/5),w=V.Cross(d,U)*r*.39f;
 V b=tip+(d*.66f+U*.18f)*r,t=tip+(d+U*.59f)*r;
 Color petal=Color.Lerp(C(0xd18cef,.87f),C(0xffccfb,.87f),F());
 V apex=tip+(d*.69f+U*.34f)*r;
 Color edge=Color.Lerp(petal,C(0xffefff,.87f),.55f);
 T(tip,b+w,b-w,petal);
 Q(b+w,t+w*.53f,t-w*.53f,b-w,edge);
 }
 T(tip-X*r*.26f,tip+U*r*.66f,tip+X*r*.26f,C(0xffb865,.13f));
 T(tip-Z*r*.26f,tip+U*r*.66f,tip+Z*r*.26f,C(0xffcb78,.13f));
 }
 static Color gold=C(0xe6ae78,0);
 static void Glow(V p,float radius){
 var g=GameObject.CreatePrimitive(PrimitiveType.Quad);
 Object.DestroyImmediate(g.GetComponent<Collider>());g.name="Aureole";
 g.transform.SetParent(group);g.transform.position=p;g.transform.localScale=V.one*radius;
 g.GetComponent<MeshRenderer>().sharedMaterial=halo;
 }
 static void Lantern(V p,bool hanging=true){
 if(!hanging){Cage(p,false);return;}
 var prev=group;
 var pivot=Obj("Wind chime",p+U*.84f);
 group=pivot.transform;hangingLights.Add(pivot.AddComponent<Pendant>());
 var saveV=vs;var saveC=cs;var saveI=ids;
 vs=new();cs=new();ids=new();
 Cage(p,true);
 Flush("Chime "+hangingLights.Count);
 group=prev;vs=saveV;cs=saveC;ids=saveI;
 }
 static void Cage(V p,bool hanging){
 Glow(p,2.1f);
 if(hanging)Rod(p+U*.31f,p+U*.84f,.018f,gold);
 Disc(p+U*.31f,.184f,.047f,6,gold,gold);
 for(int j=0;j<6;j++){
 V d=D(j*tau/6),e=D((j+1)*tau/6);
 V a=p+d*.164f+U*.27f,b=p+d*.148f-U*.12f;
 Rod(a,b,.012f,gold);Rod(b,p-U*.34f,.014f,gold);
 Q(a,b,p+e*.148f-U*.12f,p+e*.164f+U*.27f,glass);
 T(p+d*.095f,p+e*.095f,p+U*.235f,C(0xffaa46,.13f));
 T(p+d*.095f,p+e*.095f,p-U*.19f,C(0xffa74b,.13f));}
 Crystal(p-U*.47f,U*.17f,.058f);}
 static int sector=-1;
 static void Meadow(V p,float min,float max,int count,bool gap=false){
 for(int i=0;i<count;i++){V v=D(sector<0?F(0,tau):(sector+F())*tau/8)*F(min,max);
 if(p.z== -34 && v.z>0 && Abs(v.x)<1.12f)continue;
 if(gap&&((Abs(v.x)<2.9f&&v.z<0)||(Abs(v.z)<2&&v.x<0)||(Abs(v.x-6)<2.7f&&v.z>0)))continue;
 V pt=p+v;
 if(!distant){
 if(p.z>18&&v.z>0&&Abs(v.x)<1.5f)continue;
 if(gap) {bool busy=false;for(int j=0;j<4;j++)if((v-D((j+.5f)*PI/2+(j==0?.21f:0))*12.51f).sqrMagnitude<.91f)busy=true;if(busy)continue;}
 if(p.z< -28){
 if(Abs(pt.x+3)<1.08f&&pt.z> -34)continue;
 if(P(Abs(pt.x+3)-1.46f,0,pt.z+31.6f).magnitude<.53f)continue;
 if(count>300&&P(Abs(pt.x+3)-1.78f,0,pt.z+30.35f).magnitude<.93f)continue;
 if((pt-P(-6,1.4f,-32)).magnitude<1.02f)continue;}
 if(p.z>15&&((pt.x>3.65f&&pt.x<8.4f&&pt.z<17)||pt.x>15.3f&&Abs(pt.z-20)<2.75f))continue;
 if(p.x< -20&&v.x>0&&Abs(v.z)<1.2f)continue;
 if(v.magnitude>max-.135f)continue;}
 if(distant)Bud(p+v,F(.1f,.39f));
 else Flower(p+v,F(.14f,.49f));}}
 static void Star(V p,float h){
 Disc(p+U*.65f,.48f,.65f,8,pearl,violet);V o=p+U*(.64f+h);
 for(int i=0;i<8;i++){V a=o+(X*Sin(i*PI/4)+U*Cos(i*PI/4))*h*(i%2==0?1:.32f);
 V b=o+(X*Sin((i+1)*PI/4)+U*Cos((i+1)*PI/4))*h*(i%2==1?1:.32f);Rod(a,b,h*.095f,glass);Rod(a-Z*.08f,b-Z*.08f,.019f,light);}
 }
 static void Stairs(V p,int n,float width,float rise,float run){
 for(int j=0;j<n;j++){V a=p+U*rise*(j+1)+Z*run*j-X*width*.5f,b=a+X*width;
 Q(a,a+Z*run,b+Z*run,b,tile);Q(a,b,b-U*rise,a-U*rise,white);Rod(a,b,.022f,pearl);
 foreach(int sign in new[]{-1,1}){
 V e=sign<0?a:b; V f=e+Z*run;
 Q(e,f,f-U*.26f,e-U*(rise+.26f),violet);
 V lip=e+X*sign*.068f+U*.04f;
 Rod(lip,lip+Z*run,.088f,white,6);
 Rod(lip+U*.08f,lip+U*.08f+Z*run,.019f,gold,5);
 if(j>0)Rod(lip-U*rise,lip,.078f,white,6);
 }
 if(j==0)Q(a-U*rise,a-U*(rise+.26f),b-U*(rise+.26f),b-U*rise,violet);
 Q(a-U*(rise+.26f),b-U*(rise+.26f),b+Z*run-U*.26f,a+Z*run-U*.26f,violet);
 }
 }

 static void Pavilion(){
 Start("02  •  Pavilion");
 V o=U*.6f;
 for(int i=0;i<10;i++){
 float a=(i+.5f)*tau/10,b=(i+1.5f)*tau/10;
 V u=D(a),v=D(b),p=o+u*4.55f;
 Rod(p,p+U*4,.22f,glass,8);
 Rod(p+U*3.94f,p+U*3.94f-u*.68f,.043f,gold);Lantern(p+U*3.1f-u*.68f);
 for(int k=0;k<2;k++){V d=(D(a+(k==0?1:-1)*tau/10)-u).normalized;
 for(int j=0;j<9;j++){V Rib(float t)=>p+U*(2.81f+1.11f*Sin(t))+d*(1.405f-1.24f*Cos(t));
 Rod(Rib(j*PI/18),Rib((j+1)*PI/18),.049f,gold);
 if(j==8)Rod(Rib(PI/2),Rib(PI/2)-U*.215f,.048f,gold);}}
 Box(p+2*U,P(.42f,4,.42f));
 for(int j=0;j<4;j++){V d=D(j*PI/2)*.216f;Rod(p+d,p+d+U*4,.021f,pearl);}
 foreach(float y in new[]{.1f,.28f,3.75f,3.95f})Disc(p+U*y,.32f,.12f,8,pearl,glass);
 for(int j=0;j<8;j++){
 V Roof(int s,int k){float f=s/8f;float petal=Sin(f*PI);
 float r=new[]{1.04f,3.1f,4.65f,5.65f+petal*.65f}[k];
 float y=new[]{6.3f,5.36f,4.84f,5.01f+petal*.63f}[k];
 return o+D(Lerp(a,b,f))*r+U*(y-.83f);}
 for(int k=0;k<3;k++){V l=Roof(j,k),m=Roof(j+1,k),n=Roof(j+1,k+1),r=Roof(j,k+1);
 T(l,m,n,j%2==0?glass:C(0xe5adda,.75f));T(l,n,r,C(0xffd4d8,.75f));
 if(j==0||j==4)Rod(l,r,.038f,pearl);if(k==2)Rod(n,r,.043f,light);}
 V edge=Roof(j,3),end=Roof(j+1,3);
 V Base(int s)=>o+V.Lerp(u,v,s/8f)*4.55f+U*(4-.28f*Sin(s/8f*PI));
 Q(Base(j),Base(j+1),end,edge,glass);Rod(Base(j),Base(j+1),.028f,pearl);
 }}
 Disc(o+U*5.88f,1.1f,.43f,10,pearl,glass);Crystal(o+U*5.85f,U*.49f,.76f);
 foreach(float r in new[]{1.25f,1.49f,2.2f,4.24f,4.8f})Ring(o+.016f*U,r,.048f,light);
 for(int i=0;i<12;i++){V d=D(i*tau/12),e=D((i+.5f)*tau/12);T(o+U*.018f+d*1.6f,o+U*.018f+e*2.14f,o+U*.018f+D((i+1)*tau/12)*1.6f,pearl);}
 Flush("Opal canopy");
 }
 static void Hall(){
 Start("03  •  Gallery");
 V p=P(9,1.81f,21);Isle(p,8.98f);Meadow(p,7.3f,8.95f,1550);
 for(int row=0;row<2;row++){
 V start=p-X*6+Z*(row*5-2);
 for(int j=0;j<=5;j++){
 V a=start+X*j*2.4f;if(j<5)Lantern(a+X*1.2f+U*2.88f);
 Filigree(a);Rod(a,a+U*4,.42f,white,4);Box(a+U*2,P(.68f,4,.68f),PI*.25f);
 Disc(a+U*.24f,.55f,.24f,8,white,violet);Disc(a+U*.28f,.548f,.04f,8,white,gold);
 Disc(a+U*.38f,.46f,.1f,8,white,white);Disc(a+U*3,.48f,.19f,8,pearl,violet);
 foreach(float height in new[]{.46f,2.75f,3.08f,3.83f})Disc(a+U*height,.43f,.035f,4,gold,gold);
 V front=a-Z*.423f+U*1.56f;
 for(int k=0;k<4;k++){
 V Frame(int f)=>front+X*(.125f*Sin(f*PI*.5f))+U*(.57f*Cos(f*PI*.5f));
 Rod(Frame(k),Frame(k+1),.021f,gold);T(Frame(k),Frame(k+1),front-Z*.091f,glass);}
 Rod(front-U*.28f,front+U*.28f,.028f,C(0xffbf66,.13f));
 if(j==5)continue;
 for(int s=0;s<12;s++){
 V Arc(float t)=>a+X*(1.2f-Cos(t)*1.03f)+U*(2.62f+Sin(t)*1.05f);
 V l=Arc(PI*s/12),r=Arc(PI*(s+1)/12);
 Q(l,r,P(r.x,p.y+4,r.z),P(l.x,p.y+4,l.z),white);Rod(l,r,.067f,pearl);
 V outer=Z*(row==0?-1:1);
 Rod(l+outer*.069f,r+outer*.069f,.017f,gold);
 Rod(l+U*.139f+outer*.016f,r+U*.139f+outer*.016f,.013f,gold);
 if(s%2==0){V gem=l+U*.203f+outer*.018f;
 Q(gem+U*.057f,gem+X*.029f,gem-U*.057f,gem-X*.029f,gold);}}}
 Rod(start+U*4-X*.6f,start+U*4+X*12.6f,.21f,white);
 foreach(float h in new[]{3.83f,4.06f})Rod(start+U*h-X*.6f+Z*(row==0?-.2f:.2f),start+U*h+X*12.6f+Z*(row==0?-.2f:.2f),.029f,gold);
 for(int j=0;j<22;j++){V a=start+X*(j*.6f-.6f)+U*4+Z*(row*2-1)*.62f,b=a+U*1.33f-Z*(row*2-1)*3.12f;
 Q(a,b,b+X*.6f,a+X*.6f,glass);Rod(a,b,.04f,pearl);}}
 Crystal(p+X*7.62f,U*9.35f,.91f);Lotus(p+X*6.56f-Z*3.57f,2.18f);Star(p-X*6-Z*4,1);
 Box(p+X*7.62f+U*2,P(1.05f,4,1.05f));
 Flush("Pearl arcade");
 }
 static V Pad(int i)=>P(-3*(1-i/6f)+Sin(i*PI/3)*.43f,1.085f-i*.323f,-27.94f+i*2.155f);
 static void Glints(){
 var go=Obj("Sun catches",V.zero);
 var v=new List<V>();var normals=new List<V>();var uv=new List<Vector2>();var triangles=new List<int>();
 void Add(V p,V n){
 int f=v.Count;
 for(int i=0;i<4;i++){v.Add(p);normals.Add(n.normalized);uv.Add(new Vector2(i==0||i==3?-1:1,i<2?-1:1));}
 triangles.AddRange(new[]{f,f+1,f+2,f,f+2,f+3});}
 for(int i=0;i<10;i++){
 V d=D((i+.5f)*tau/10);
 Add(d*4.55f+U*4.55f,P(-.49f,.43f,-.27f)+d*.16f);
 Add(d*4.55f+U*.882f,P(-.43f,.63f,-.36f)+d*.29f);
 Add(d*5.65f+U*4.79f,P(-.59f,.36f,-.33f)+d*.14f);}
 for(int row=0;row<2;row++)for(int j=0;j<6;j++){
 V a=P(3+j*2.4f,1.81f,19+5*row);
 Add(a+U*2.13f-Z*.425f,P(-.48f,.36f,-.32f));
 Add(a+U*3-Z*.49f,P(-.43f,.25f,-.49f));}
 for(int j=-1;j<=1;j+=2){
 Add(P(-3+j*1.46f,3.05f,-31.6f),P(-.59f-.23f*j,.56f,-.38f));
 Add(P(-3+j*1.78f,2.63f,-30.35f),P(-.65f-.24f*j,.59f,-.41f));}
 var mesh=new Mesh{name="Facet sparks"};mesh.SetVertices(v);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.SetTriangles(triangles,0);
 mesh.bounds=new Bounds(mesh.bounds.center,mesh.bounds.size+V.one*2);
 AssetDatabase.CreateAsset(mesh,folder+"Gleam.asset");go.AddComponent<MeshFilter>().sharedMesh=mesh;
 go.AddComponent<MeshRenderer>().sharedMaterial=Make("Gleam",6);
 }
 static void Rafts(CharacterController player){
 Start("07  •  Suspended opals");
 var tide=group.gameObject.AddComponent<Tide>();tide.walker=player;tide.anchors=new V[35];tide.steps=new Transform[35];
 var parent=group;
 for(int i=0;i<35;i++){
 bool west=i>=7&&i<14||i>=31;float r=i>=14?.975f:west?.973f:1.03f;
 V center=i>=14?Reach(i-14):west?P(-11.94f-(i-7)*2,.115f,0):Pad(i);
 Transform node=Obj("Opal "+(i+1),center).transform;group=node;
 tide.anchors[i]=center;tide.steps[i]=node;
 Disc(center,r,.17f,12,C(0xffe4f0,.75f),glass);
 Ring(center+.005f*U,r-.008f,.022f,light,12);
 Ring(center+.006f*U,r-.068f,.012f,gold,12);
 Ring(center+.007f*U,r*.51f,.009f,pearl,48);
 for(int k=0;k<12;k++){
 V a=D(k*tau/12),b=D((k+1)*tau/12),d=D((k+.5f)*tau/12);
 Rod(center+a*r-U*.147f,center+b*r-U*.147f,.013f,gold,4);
 V o=center+U*.008f;
 T(o+a*r*.89f,o+b*r*.89f,o+d*r*.81f,pearl);
 Q(o+d*r*.79f,o+d*r*.68f+a*.064f,o+d*r*.55f,o+d*r*.68f+b*.064f,gold);}
 Flush("Opal "+(i+1),true);
 Box(center-U*.102f,west?P(2.1f,.178f,1.51f):P(1.65f,.178f,2.3f));
 group=parent;}
 }
 static void Filigree(V a){
 // Two fine borders, recessed plum panels and a gilt petal motif on each pier.
 for(int j=0;j<4;j++){
 V n=D((j+.5f)*PI/2),u=D((j+1.5f)*PI/2);
 V p=a+n*.299f+U*1.59f;
 V At(float x,float y)=>p+u*x+U*y;
 for(int side=-1;side<=1;side+=2){
 Rod(At(side*.273f,-1.12f),At(side*.273f,1.13f),.011f,gold,5);
 Rod(At(side*.246f,-1.12f),At(side*.246f,1.13f),.008f,pearl,4);
 foreach(int end in new[]{-1,1}){
 V curve(float f)=>At(side*(.216f-.212f*Sin(f*PI*.5f)),end*(1.05f-.39f*(1-Cos(f*PI*.5f))));
 for(int k=0;k<8;k++)Rod(curve(k/8f),curve((k+1)/8f),.008f,gold,4);
 }}
 for(int h=-1;h<=1;h+=2){
 V l=At(0,h*.925f);
 Q(l-U*.108f,l+u*.048f,l+U*.108f,l-u*.048f,C(0x86508f,1));
 Q(l-U*.074f+n*.002f,l+u*.027f+n*.002f,l+U*.074f+n*.002f,l-u*.027f,gold);}
 }
 foreach(float h in new[]{.31f,.392f,2.79f,2.995f,3.805f})Disc(a+U*h,.47f,.024f,8,gold,gold);
 }
 static void World(){
 Start("01  •  Promenade");
 Disc(-U*1.2f,13.9f,.15f,32,tile,violet);Disc(V.zero,10.9f,1.19f,64,tile,white);
 Disc(U*.6f,5.05f,.6f,10,tile,violet,PI/10);
 Stairs(P(0,-1.2f,-13.62f),7,4.6f,1.207f/7,.435f);
 Stairs(P(0,0,-6.15f),4,2.85f,.1515f,.35f);
 Disc(P(9,1.81f,21),8.98f,.36f,32,tile,white);
 Stairs(P(6,0,7.6f),12,4.1f,1.822f/12,.52f);
 Disc(P(-3,1.4f,-34),5,.7f,32,tile,white);
 Disc(P(-29,.12f,0),4,.4f,32,tile,glass);
 Flush("Walkable terraces",true);
 Start("04  •  Lavender gardens");
 Isle(-U*1.2f,13.9f);
 for(int i=0;i<8;i++){
 sector=i;Meadow(-U*1.2f,11,13.83f,730,true);Flush("Garden "+i);}
 sector=-1;
 Isle(P(-3,1.4f,-34),5);Lotus(P(-6.45f,1.4f,-32.49f),2.6f);Meadow(P(-3,1.4f,-34),3.39f,5,1400);
 Box(P(-6.45f,2.2f,-32.49f),P(1.42f,1.6f,1.42f));Flush("Landing");
 Isle(P(-29,.12f,0),4);Lotus(P(-30.3f,.12f,0),3.48f);Meadow(P(-29,.12f,0),2,4,890);
 Box(P(-30.3f,1,0),P(2.42f,1.8f,2.42f));Flush("West");
 for(int j=0;j<64;j++){float a=j*tau/64;
 V m=D(a+PI/64)*10.6f;if(Abs(m.x)<3||Abs(m.z)<2||(m.z>0&&Abs(m.x-6)<3))continue;
 V l=D(a)*10.6f,r=D(a+tau/64)*10.6f;
 Rod(l+U*.17f,r+U*.17f,.21f,white,4);Q(l+U*.28f,r+U*.28f,r+U*.97f,l+U*.97f,glass);
 Rod(l+U*.97f,r+U*.97f,.044f,pearl);Rod(l,l+U,.042f,pearl);
 Box(m+U*.5f,P(1.06f,1,.28f),a+PI/64);}
 for(int j=0;j<4;j++){V d=D((j+.5f)*PI/2+(j==0?.21f:0));Lotus(d*12.51f-U*1.2f,2.19f);Box(d*12.51f-U*.55f,P(1.24f,1.3f,1.24f));if(j!=0){Star(d*9.49f,.91f);Box(d*9.49f+U*.4f,P(.8f,.8f,.8f));}}
 for(int j=1;j<4;j++){V b=D(j*PI/2+.97f)*7.94f,f=D(j*PI/2+.97f+PI/2);
 Rod(b+U*.49f-f,b+U*.49f+f,.22f,white,4);foreach(int s in new[]{-1,1})Rod(b+s*f*.79f,b+s*f*.79f+U*.48f,.12f,violet);Box(b+U*.31f,P(2,.62f,.38f),j*PI/2+.97f);}
 for(int j=0;j<3;j++)Ring(U*.02f,8.85f+j*.16f,.035f,pearl);
 for(int j=0;j<10;j++){float a=j*tau/10+.15f;
 V p=D(a)*8.21f;if(Abs(p.x)<2||Abs(p.z)<2||p.x>3&&p.z>3||Abs(Cos(2*(a-.97f)))>.89f)continue;
 Box(p+U*.49f,P(.42f,.98f,.42f));
 Disc(p+U*.32f,.26f,.32f,8,gold,violet);Crystal(p+U*.32f,U*.77f,.16f);
 Glow(p+U*.54f,1.34f);Rod(p+U*.33f,p+U*.66f,.051f,C(0xff9944,.13f));}
 for(int side=-1;side<=1;side+=2){
 V p=P(-3+side*1.78f,1.4f,-30.35f);Lotus(p,1.23f);
 Meadow(p,.35f,.89f,165);
 V post=P(-3+side*1.46f,1.4f,-31.6f);
 Disc(post+U*.17f,.35f,.17f,8,white,violet);
 Disc(post+U*.21f,.30f,.04f,8,gold,gold);
 Disc(post+U*.48f,.255f,.28f,8,white,violet);
 Disc(post+U*.52f,.29f,.04f,8,white,gold);
 for(int k=0;k<8;k++){
 V basePt=post+D(k*tau/8)*.255f;
 Rod(basePt+U*.214f,basePt+U*.479f,.012f,gold);
 V tip=post+D((k+.5f)*tau/8)*.237f+U*.347f,w=D((k+.5f)*tau/8+PI*.5f)*.037f;
 Q(tip+U*.086f,tip+w,tip-U*.086f,tip-w,pearl);
 Q(tip+U*.086f,tip-w,tip+U*.028f+D((k+.5f)*tau/8)*.027f,tip+w,glass);}
 Lantern(post+U*.91f,false);Crystal(post+U*1.36f,U*.29f,.091f);
 Rod(post+U*.51f,post+U*.65f,.07f,gold);
 for(int k=0;k<6;k++){
 V a=post+U*1.27f+D(k*tau/6)*.221f,b=post+U*1.27f+D((k+1)*tau/6)*.221f;
 T(a,b,post+U*1.41f,violet);Rod(a,post+U*1.41f,.01f,gold);}
 Disc(post+U*1.27f,.23f,.035f,6,gold,gold);
 Box(post+U*.75f,P(.4f,1.5f,.4f));
 Glow(p+U*.33f,1.3f);
 }
 Flush("Flower beds");
 Pavilion();Hall();
 Start("05  •  Sky archipelago");
 distant=true;
 for(int j=0;j<14;j++){V p=D((j+.17f)*tau/14)*F(44,58)+U*F(-10,11);float r=F(2.4f,5.1f);
 if(j==0)p=P(-17,7,54);if(j==1)p=P(38,-4,41);if(j==12)p=P(-32,9,18);if(j==13)p=P(-23,6,43);
 if(j==7)p=P(-8,7,-55);
 Isle(p,r);Meadow(p,.6f,r,136);if(j%2==0)Lotus(p,r*1.14f);else Star(p,r*.52f);}
 V crown=P(-7,9,34);Isle(crown,4);Meadow(crown,.7f,4,180);Star(crown,1.65f);
 
 distant=false;
 for(int j=0;j<640;j++){V p=D(F(0,tau))*F(6,37)+U*F(-6,13);float h=F(.008f,.029f);Q(p-h*X,p+U*h*2,p+h*X,p-U*h*2,C(0xffdd94,.08f));}
 Flush("Distant islets");
 }

 static Material Make(string name,int mode){
 var m=new Material(Shader.Find("Aster/Prism"));m.SetFloat("_Mode",mode);
 if(mode==1){m.SetInt("_Dst",10);m.SetInt("_Depth",0);m.renderQueue=2990;}
 if(mode>=3){m.SetInt("_Dst",1);m.SetInt("_Depth",0);m.renderQueue=3000;}
 AssetDatabase.CreateAsset(m,folder+name+".mat");return m;}
 static void Globe(string name,V p,float r,Material m){
 var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);g.name=name;g.transform.SetParent(group);g.transform.position=p;g.transform.localScale=V.one*r*2;
 Object.DestroyImmediate(g.GetComponent<Collider>());var renderer=g.GetComponent<MeshRenderer>();renderer.sharedMaterial=m;}
 const string scene="Assets/Scenes/Prism.unity";
 [MenuItem("Prism/Rebuild Garden")]
 public static void Bake(){
 hangingLights.Clear();R.InitState(383);var level=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
 if(!AssetDatabase.IsValidFolder("Assets/Isles"))AssetDatabase.CreateFolder("Assets","Isles");
 halo=Make("Aureole",4);prism=Make("Moonstone",1);mat=Make("Porcelain",0);penumbra=new Inlay();World();Beyond();
 var stone=Stonework.Bake();mat.SetTexture("_Stone",stone);prism.SetTexture("_Stone",stone);
 mat.SetTexture("_Sunlit",penumbra.Finish());penumbra=null;
 Start("06  •  Atmosphere");
 var sky=Make("Sky",2);sky.renderQueue=2490;
 var density=Strata.Bake();sky.SetTexture("_Cirrus",density);mat.SetTexture("_Cirrus",density);
 Globe("Cloud sea",V.zero,224,sky);
 var skyMesh=new Mesh{name="Meteor shower"};var skyPoints=new List<V>();var coord=new List<Vector2>();var idx=new List<int>();
 float[] delays={0,.56f,.23f,1.07f,.92f,1.44f};
 float[] levels={.371f,.574f,.172f,.299f,.715f,.136f};
 for(int i=0;i<24;i++){
    int a=skyPoints.Count;
    for(int j=0;j<4;j++){
        skyPoints.Add(P(i,delays[i%6],levels[i%6]));
        coord.Add(new Vector2(j==0||j==3?0:1,j<2?-1:1));}
    idx.AddRange(new[]{a,a+1,a+2,a,a+2,a+3});}
 skyMesh.SetVertices(skyPoints);skyMesh.SetUVs(0,coord);skyMesh.SetTriangles(idx,0);
 skyMesh.bounds=new Bounds(V.zero,V.one*600);
 AssetDatabase.CreateAsset(skyMesh,folder+"Perseids.asset");
 var trail=new Material(Shader.Find("Aster/Perseids"));AssetDatabase.CreateAsset(trail,folder+"Perseids.mat");
 var streaks=Obj("Meteor shower",V.zero);streaks.AddComponent<MeshFilter>().sharedMesh=skyMesh;streaks.AddComponent<MeshRenderer>().sharedMaterial=trail;
 
 var bank=new Material(Shader.Find("Aster/Nimbus"));bank.SetTexture("_Cirrus",density);
 AssetDatabase.CreateAsset(bank,folder+"Nimbus.mat");
 void Cloud(float x,float y,float z,float w,float h,float d){
 var g=GameObject.CreatePrimitive(PrimitiveType.Sphere);
 Object.DestroyImmediate(g.GetComponent<Collider>());g.name="Drifting cirrus";g.transform.SetParent(group);
 g.transform.position=P(x,y,z);g.transform.localScale=P(w,h,d);g.GetComponent<MeshRenderer>().sharedMaterial=bank;}
 Cloud(-21,-4,-17,27,8,14);Cloud(21,-6,-22,30,10,19);
 Cloud(23,-2,-4,16,8,13);Cloud(-18,-4.6f,12,22,10,14);Cloud(-28,2,24,22,8,14);
 Cloud(0,1,45,44,12,15);Cloud(19,-5,10,15,8,15);Cloud(-3,-7,-25,18,6,11);
 Cloud(-37,-2,-19,29,12,17);Cloud(10,2,-56,56,14,24);
 Cloud(42,3,14,20,10,29);Cloud(-54,1,4,25,13,26);
 Cloud(-4,-7.1f,-12,30,8.6f,19);Cloud(11,-7.9f,-6,20,10,21);
 Cloud(-14,-6.8f,1,23,9,21);Cloud(4,-8,16,33,11,28);
 Cloud(-24,-5.9f,-3.5f,20,7.4f,16);Cloud(-1,-6,-30,28,7.2f,17);
 Cloud(5,-5.7f,-20,17,6,13);Cloud(-8,-6.6f,-19,18,6,12);
 Cloud(13,-5.5f,25,20,8,17);Cloud(-31,-7,7,24,8,18);
 Cloud(8,-6,55,33,12,21);Cloud(7,-5,79,39,14,24);Cloud(11,-4,97,48,12,26);
 Cloud(-17,1,108,30,14,24);Cloud(27,0,127,31,10,19);Cloud(40,-5,93,32,15,28);
 Glints();var bubble=Make("Bubble",3);
 var pollen=Make("Fireflies",5);
 var plane=GameObject.CreatePrimitive(PrimitiveType.Quad);
 Object.DestroyImmediate(plane.GetComponent<Collider>());plane.name="Pollen • drift";
 plane.transform.SetParent(group);plane.GetComponent<MeshRenderer>().sharedMaterial=pollen;
 var mesh=new Mesh{name="Pollen"};
 var points=new List<V>();var uvs=new List<Vector2>();var tris=new List<int>();
 for(int i=0;i<790;i++){
 V pt=i<160?P(-3,1.68f,-34)+D(F(0,tau))*F(2.3f,4.7f):i<360?D(F(0,tau))*F(6.4f,12.7f):P(9,2,21)+D(F(0,tau))*F(4,8);
 if(i>=460){
       float x=F(-8,8),z=F(-9,9);
       pt=i<710?P(9+x,Hill(x,z)+.21f,102+z):P(9+x*.23f,2.89f,46+z*.71f);}
 pt.y+=F(0,1.05f);float r=F(.032f,.095f);
 int first=points.Count;
 for(int j=0;j<4;j++){points.Add(pt);uvs.Add(new Vector2((j==0||j==3)?-r:r,j<2?-r:r));}
 tris.AddRange(new[]{first,first+1,first+2,first,first+2,first+3});}
 mesh.SetVertices(points);mesh.SetUVs(0,uvs);mesh.SetTriangles(tris,0);
 mesh.bounds=new Bounds(mesh.bounds.center,mesh.bounds.size+V.one*4);
 AssetDatabase.CreateAsset(mesh,folder+"Pollen.asset");plane.GetComponent<MeshFilter>().sharedMesh=mesh;
 for(int i=0;i<8;i++){
 V near=D(i*tau/8+.14f)*F(5.8f,8.2f)+U*F(1.38f,2.7f);
 Globe("Wild dew",near,F(.074f,.18f),bubble);}
 for(int i=0;i<19;i++)Globe("Dew",D(F(0,tau))*F(14,43)+U*F(-6,14),F(.12f,.55f),bubble);
 group=null;var player=Obj("Visitor",P(-3,1.44f,-34));var cc=player.AddComponent<CharacterController>();
 cc.height=1.74f;cc.center=U*.87f;cc.radius=.28f;cc.skinWidth=.025f;cc.stepOffset=.42f;cc.minMoveDistance=0;
 var cam=Obj("Main Camera",P(10,7.35f,-43)).AddComponent<Camera>();cam.tag="MainCamera";cam.transform.SetParent(player.transform);cam.transform.rotation=Quaternion.Euler(9.2f,-13,0);cam.fieldOfView=32;cam.nearClipPlane=.045f;cam.farClipPlane=300;cam.allowHDR=true;
 var data=cam.GetUniversalAdditionalCameraData();data.requiresColorTexture=true;data.renderPostProcessing=true;
 data.antialiasing=AntialiasingMode.FastApproximateAntialiasing;
 var driver=AssetDatabase.LoadAssetAtPath<UniversalRenderPipelineAsset>("Assets/Settings/PC_RPAsset.asset");
 driver.supportsCameraDepthTexture=false;EditorUtility.SetDirty(driver);
 var rendererData=AssetDatabase.LoadAssetAtPath<UniversalRendererData>("Assets/Settings/PC_Renderer.asset");
 foreach(var effect in rendererData.rendererFeatures)if(effect!=null&&effect.name.Contains("AmbientOcclusion")){effect.SetActive(false);EditorUtility.SetDirty(effect);}
 EditorUtility.SetDirty(rendererData);
 data.antialiasingQuality=AntialiasingQuality.High;
 var volume=Obj("Dusk • glow",V.zero).AddComponent<Volume>();volume.isGlobal=true;volume.priority=10;
 var profile=ScriptableObject.CreateInstance<VolumeProfile>();AssetDatabase.CreateAsset(profile,folder+"Dusk.asset");
 var glow=profile.Add<Bloom>();glow.threshold.Override(.8f);glow.intensity.Override(.39f);glow.scatter.Override(.69f);
 AssetDatabase.AddObjectToAsset(glow,profile);
 var grade=profile.Add<ColorAdjustments>();grade.contrast.Override(7);grade.saturation.Override(5);grade.postExposure.Override(.045f);
 AssetDatabase.AddObjectToAsset(grade,profile);volume.sharedProfile=profile;EditorUtility.SetDirty(profile);
 foreach(var lamp in hangingLights)lamp.visitor=player.transform;
 player.AddComponent<Nightfall>().eyes=cam;player.AddComponent<Stroll>();player.AddComponent<Breeze>();player.AddComponent<Skylight>();
 Rafts(cc);
 var inner=Stonework.Capture(P(0,2.36f,0),"Rotunda");
 var outer=Stonework.Capture(P(9,3.25f,21.6f),"Arcade");
 foreach(var m in new[]{mat,prism}){m.SetTexture("_Court",inner);m.SetTexture("_Hall",outer);EditorUtility.SetDirty(m);}
 EditorSceneManager.SaveScene(level,scene);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(scene,true)};
 PlayerSettings.productName="Prism Nocturne";PlayerSettings.fullScreenMode=FullScreenMode.Windowed;PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;
 AssetDatabase.SaveAssets();
 Physics.SyncTransforms();
 var tide=group.GetComponent<Tide>();float sim=0;
 void Walk(V target){
 for(int i=0;i<1100;i++){var v=target-player.transform.position;v.y=0;if(v.magnitude<.09f){Debug.Log("REACHED "+player.transform.position);return;}
 tide.Advance(sim+=.035f);cc.Move(v.normalized*.065f-U*.053f);if(player.transform.position.y< -4)break;}
 throw new System.Exception("Blocked on way to "+target+" at "+player.transform.position);}
 Walk(P(0,0,-14));Walk(V.zero);Walk(P(0,0,6));Walk(P(6,0,7.5f));Walk(P(6,0,17));Walk(P(6,0,25));Walk(P(9,0,28));
 for(int j=0;j<21;j++){
    if(j==4)Walk(P(9,0,53));if(j==10)Walk(P(9,0,75));
    if(j==17){Walk(P(9,0,102));Walk(P(20,0,102));}
    Walk(Reach(j));}
 Walk(P(32,0,102));
 for(int j=20;j>=0;j--){
    if(j==16){Walk(P(9,0,102));Walk(P(9,0,91));}
    if(j==9)Walk(P(9,0,67));if(j==3)Walk(P(9,0,39));Walk(Reach(j));}
 Walk(P(9,0,26));
 cc.enabled=false;player.transform.position=U*.66f;cc.enabled=true;Walk(P(-6,0,-1.55f));Walk(P(-9,0,0));Walk(P(-28,0,0));Walk(P(-9,0,0));Walk(P(-5.7f,0,-1.7f));Walk(P(0,0,-7));Walk(P(0,0,-14));Walk(P(-3,0,-34));
 for(int deck=0;deck<6;deck++){
 int index=new[]{3,10,15,21,26,32}[deck];
 cc.enabled=false;player.transform.position=tide.steps[index].position+U*.035f;cc.enabled=true;
 float worst=0;
 for(int k=0;k<420;k++){
 tide.Advance(sim+=1/60f);
 cc.Move(-U*.0333f);
 worst=Max(worst,Abs(player.transform.position.y-tide.steps[index].position.y));}
 Debug.Log("RIDE "+index+" error "+worst);
 if(worst>.07f)throw new System.Exception("Unstable raft");}
 }
 public static void Build(){
 if(ShaderUtil.ShaderHasError(Shader.Find("Aster/Perseids"))||ShaderUtil.ShaderHasError(Shader.Find("Aster/Prism"))||ShaderUtil.ShaderHasError(Shader.Find("Aster/Nimbus")))throw new System.Exception("Prism shader failed to compile");
 EditorUserBuildSettings.SetPlatformSettings(BuildPipeline.GetBuildTargetName(BuildTarget.StandaloneOSX),"Architecture","x64arm64");
 var res=BuildPipeline.BuildPlayer(new[]{scene},"../Prism-Starlight.app",BuildTarget.StandaloneOSX,BuildOptions.None);
 if(res.summary.result!=BuildResult.Succeeded)throw new System.Exception("Build failed");}
}
