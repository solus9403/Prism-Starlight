using UnityEngine;
using UnityEditor.SceneManagement;
using System.IO;
public static class Starlight {
 public static void Check(){
    EditorSceneManager.OpenScene("Assets/Scenes/Prism.unity");
    var cam=Camera.main;
    cam.transform.position=new Vector3(9,7.44f,102);
    cam.transform.rotation=Quaternion.Euler(-23,0,0);cam.fieldOfView=65;
    var night=Object.FindAnyObjectByType<Nightfall>();
    night.Tick(0,true);
    float last=0;int count=0;
    for(int i=1;i<=36000;i++){
        float t=i*.1f;
        night.Tick(t,false);
        var v=Shader.GetGlobalVector("_Perseids");
        if(v.x==last)continue;
        if(v.w!=2 || t-last<44.99f || t-last>90.11f)throw new System.Exception("Invalid meteor interval");
        last=t;count++;
    }
    if(count<39 || last<3509)throw new System.Exception("No meteor");
    Debug.Log("Meteor events in simulated hour: "+count);
    var rt=new RenderTexture(1920,1080,24);cam.targetTexture=rt;
    var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
    void Shot(string name){
        cam.Render();cam.Render();RenderTexture.active=rt;
        tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
        File.WriteAllBytes("../"+name+".png",tex.EncodeToPNG());RenderTexture.active=null;
    }
    night.Tick(3601,true);
    night.Tick(3614,false);Shot("Starlight");
    Shader.SetGlobalVector("_Perseids",new Vector4(3612.88f,0,.08f,2));Shot("Solitary");
    cam.targetTexture=null;rt.Release();
 }
 public static void Release(){Check();Garden.Build();}
}
