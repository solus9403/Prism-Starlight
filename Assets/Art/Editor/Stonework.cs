using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;
using System.Threading.Tasks;
public static class Stonework {
    const int N=2048;
    static float Noise(float x,float y,int size){
        x*=size;y*=size;int i=FloorToInt(x),j=FloorToInt(y);
        x-=i;y-=j;x=x*x*(3-2*x);y=y*y*(3-2*y);
        float H(int a,int b){
            uint v=(uint)((a&(size-1))+1373*(b&(size-1)));
            v^=v>>16;v*=0x7feb352d;v^=v>>15;v*=0x846ca68b;v^=v>>16;
            return (v&65535)/65535f;
        }
        return LerpUnclamped(LerpUnclamped(H(i,j),H(i+1,j),x),LerpUnclamped(H(i,j+1),H(i+1,j+1),x),y);
    }
    static float F(float u,float v,int n,int count){
        float f=0,w=.52f;
        for(int k=0;k<count;k++){f+=w*Noise(u,v,n);n*=2;w*=.505f;}
        return f;
    }
    public static Texture2D Bake(){
        var prior=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Isles/Alabaster.asset");
        if(prior!=null)return prior;
        var h=new float[N*N];var colors=new Color32[h.Length];
        Parallel.For(0,N,y=>{
            for(int x=0;x<N;x++){
                int i=y*N+x;float u=x/(float)N,v=y/(float)N;
                float flow=F(u,v,4,7),dust=F(u+.13f,v,128,4);
                float a=u+.146f*flow+.0035f*dust,b=v+.22f*flow;
                float stone=F(a,b,8,7);
                float line=Abs(stone-.53f);
                float vein=Exp(-line*110)+.43f*Exp(-line*23);
                float hair=Exp(-Abs(F(a+.23f,b,16,6)-.49f)*166);
                float pore=Max(0,dust-.705f)*3.5f;
                h[i]=stone*.32f+dust*.125f-vein*.082f-hair*.066f-pore*.2f;
                colors[i]=new Color(Clamp01(.54f+(stone-.5f)*.91f+(flow-.5f)*.55f+.25f*(dust-.5f)-vein*.26f+hair*.32f),Clamp01(.21f+vein*.53f+hair*.19f+dust*.29f+pore),0,0);
            }
        });
        Parallel.For(0,N,y=>{
            for(int x=0;x<N;x++){
                int i=y*N+x;
                float dx=h[y*N+(x+1)%N]-h[y*N+(x+N-1)%N];
                float dy=h[((y+1)%N)*N+x]-h[((y+N-1)%N)*N+x];
                colors[i].b=(byte)Clamp(128+460*dx,0,255);colors[i].a=(byte)Clamp(128+460*dy,0,255);
            }
        });
        var t=new Texture2D(N,N,TextureFormat.RGBA32,true,true){wrapMode=TextureWrapMode.Repeat,anisoLevel=6,filterMode=FilterMode.Trilinear};
        t.SetPixels32(colors);t.Apply(true,true);
        AssetDatabase.CreateAsset(t,"Assets/Isles/Alabaster.asset");return t;
    }
    // Capture the actual six views in the scene, then store them with filtered mip levels.
    public static Cubemap Capture(Vector3 location,string name){
        var go=new GameObject("Probe");var cam=go.AddComponent<Camera>();
        cam.nearClipPlane=.16f;cam.farClipPlane=250;cam.fieldOfView=90;cam.aspect=1;cam.allowHDR=true;
        var rt=new RenderTexture(256,256,24,RenderTextureFormat.ARGBHalf);
        var scratch=new Texture2D(256,256,TextureFormat.RGBAHalf,false,true);
        var cube=new Cubemap(256,TextureFormat.RGBAHalf,true);
        var prev=RenderTexture.active;cam.targetTexture=rt;
        var faces=new[]{Vector3.right,Vector3.left,Vector3.up,Vector3.down,Vector3.forward,Vector3.back};
        for(int f=0;f<6;f++){
            go.transform.position=location;
            go.transform.rotation=Quaternion.LookRotation(faces[f],f==2?Vector3.back:f==3?Vector3.forward:Vector3.up);
            cam.Render();RenderTexture.active=rt;
            scratch.ReadPixels(new Rect(0,0,256,256),0,0);
            var src=scratch.GetPixels();var dst=new Color[src.Length];
            for(int i=0;i<src.Length;i++)dst[i]=src[(255-i/256)*256+i%256];
            cube.SetPixels(dst,(CubemapFace)f);
        }
        cube.Apply(true,true);cube.filterMode=FilterMode.Trilinear;
        cam.targetTexture=null;RenderTexture.active=prev;rt.Release();
        Object.DestroyImmediate(rt);Object.DestroyImmediate(scratch);Object.DestroyImmediate(go);
        AssetDatabase.CreateAsset(cube,"Assets/Isles/"+name+".asset");return cube;
    }
}
