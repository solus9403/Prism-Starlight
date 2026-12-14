using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
using V=UnityEngine.Vector3;
public static class NocturnePreview {
 public static void Film(){
    EditorSceneManager.OpenScene("Assets/Scenes/Prism.unity");
    var cam=Camera.main;var tide=Object.FindAnyObjectByType<Tide>();var orbit=Object.FindAnyObjectByType<Orbit>();
    var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;
    var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
    const string path="../../work/nightroll";Directory.CreateDirectory(path);
    for(int i=0;i<540;i++){
        float t=i/30f;float u=(i%90)/89f;
        V a,b,target;
        cam.fieldOfView=63;
        switch(i/90){
            case 0:a=new V(-3,3.04f,-34);b=new V(-2.69f,3.08f,-29.96f);target=new V(0,6,0);break;
            case 1:a=new V(8.94f,4.35f,40.3f);b=new V(9.51f,4.35f,46.9f);target=new V(8.21f+1.55f*u,4.3f,51);break;
            case 2:a=new V(9,4.35f,52.9f);b=new V(10.19f,5.12f,60.8f);target=new V(9,6.21f,71);break;
            case 3:a=new V(9,5.88f,69.4f);b=new V(9,6.05f,74.85f);target=new V(8.4f,7.86f,92);break;
            case 4:a=new V(28.7f,8.22f,100.5f);b=new V(32.45f,8.32f,104.1f);target=new V(36,9.7f,102);break;
            default:a=new V(8.5f,7.44f,99.6f);b=new V(9.48f,7.44f,103.6f);target=new V(9,14.4f+u*3,126);break;
        }
        cam.transform.position=V.Lerp(a,b,u);
        cam.transform.LookAt(target);
        Shader.SetGlobalVector("_Visitor",cam.transform.position-V.up*1.64f);
        Shader.SetGlobalFloat("_NightClock",t);
        Shader.SetGlobalVector("_Perseids",new Vector4(15,0,0,1));
        Shader.SetGlobalFloat("_CineTime",t+0.01f);
        tide.Advance(t);orbit.Spin(t);cam.Render();RenderTexture.active=rt;
        tex.ReadPixels(new Rect(0,0,1280,720),0,0,false);
        File.WriteAllBytes(path+"/"+i.ToString("D3")+".jpg",tex.EncodeToJPG(95));RenderTexture.active=null;
    }
    Shader.SetGlobalFloat("_CineTime",0);
    cam.targetTexture=null;rt.Release();
 }
 public static void Package(){Garden.Build();Film();}
}
