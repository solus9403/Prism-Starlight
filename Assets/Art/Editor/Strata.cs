using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

// Periodic 3D density and sunward density packed into one filtered sample.
public static class Strata {
 public static Texture3D Bake(){
 const int N=64;
 var rng=new System.Random(603);
 var field=new float[N*N*N];
 for(int octave=0;octave<5;octave++){
 int size=4<<octave;
 var values=new float[size*size*size];
 for(int j=0;j<values.Length;j++)values[j]=(float)rng.NextDouble();
 float Sample(int x,int y,int z)=>values[(x%size)+size*((y%size)+size*(z%size))];
 float Curve(float x)=>x*x*(3-2*x);
 for(int z=0;z<N;z++)for(int y=0;y<N;y++)for(int x=0;x<N;x++){
 float a=x*size/(float)N,b=y*size/(float)N,c=z*size/(float)N;
 int l=(int)a,m=(int)b,n=(int)c;
 a=Curve(a-l);b=Curve(b-m);c=Curve(c-n);
 float Slice(int k)=>Lerp(Lerp(Sample(l,m,k),Sample(l+1,m,k),a),Lerp(Sample(l,m+1,k),Sample(l+1,m+1,k),a),b);
 field[x+N*(y+N*z)]+=Lerp(Slice(n),Slice(n+1),c)*(.49f*Pow(.55f,octave));}}
 var pixels=new Color32[field.Length];
 for(int i=0;i<pixels.Length;i++){
 int j=((i+N*3)&~63)|((i-2)&63);
 float a=field[i],b=field[j%pixels.Length];
 pixels[i]=new Color(a,Clamp01(.55f+2.5f*(a-b)),0,1);}
 var tex=new Texture3D(N,N,N,TextureFormat.RGBA32,true){name="Cirrus",wrapMode=TextureWrapMode.Repeat,filterMode=FilterMode.Bilinear};
 tex.SetPixels32(pixels);tex.Apply(true,true);AssetDatabase.CreateAsset(tex,"Assets/Isles/Cirrus.asset");return tex;
 }
}
