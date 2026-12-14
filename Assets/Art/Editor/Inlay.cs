using UnityEngine;
using static UnityEngine.Mathf;
using UnityEditor;
using System.Collections.Generic;

// Orthographic visibility from the sun. Red records solid occluders, green glass.
public sealed class Inlay {
 const int N=1024;
 readonly Color32[] map=new Color32[N*N];
 Vector2 Project(Vector3 p)=>new Vector2((p.x+.72f*p.y+44)*12,(p.z-.49f*p.y+45)*12);
 static float Det(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
 public void Stamp(List<Vector3> v,List<Color> c){
 for(int i=0;i<v.Count;i+=3){
 var p=v[i];float t=c[i].a;
 if(t>.79f&&t<.91f||t==.08f||p.y<-.75f)continue;
 Vector2 a=Project(p),b=Project(v[i+1]),d=Project(v[i+2]);
 float area=Det(b-a,d-a);
 if(Abs(area)<.01f)continue;
 int first=Max(0,FloorToInt(Min(a.x,Min(b.x,d.x)))),last=Min(N-1,CeilToInt(Max(a.x,Max(b.x,d.x))));
 int low=Max(0,FloorToInt(Min(a.y,Min(b.y,d.y)))),high=Min(N-1,CeilToInt(Max(a.y,Max(b.y,d.y))));
 for(int y=low;y<=high;y++)for(int x=first;x<=last;x++){
 var q=new Vector2(x+.5f,y+.5f)-a;
 float u=Det(q,d-a)/area,w=Det(b-a,q)/area;
 if(u<0||w<0||u+w>1)continue;
 int j=x+y*N;
 if(t==.75f)map[j].g=255;else map[j].r=255;
 }}}
 public Texture2D Finish(){
 var tex=new Texture2D(N,N,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
 tex.SetPixels32(map);tex.Apply(true,true);AssetDatabase.CreateAsset(tex,"Assets/Isles/Sunlight.asset");return tex;
 }
}
