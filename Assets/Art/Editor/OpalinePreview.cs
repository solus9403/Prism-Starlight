using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public static class OpalinePreview {
 public static void Film(){
 EditorSceneManager.OpenScene("Assets/Scenes/Prism.unity");
 var cam=Camera.main;var tide=Object.FindAnyObjectByType<Tide>();
 var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;
 var tex=new Texture2D(1280,720,TextureFormat.RGB24,false);
 string dir="../../work/roll";Directory.CreateDirectory(dir);
 for(int i=0;i<300;i++){
 float t=i/30f;
 if(i<150){
 float k=i/149f;
 cam.fieldOfView=54;
 cam.transform.position=new Vector3(-.8f-k*1.55f,2.56f,-30.81f+k*.94f);
 cam.transform.LookAt(new Vector3(-1.46f,.96f,-24.1f));
 }else{
 float k=(i-150)/149f;cam.fieldOfView=57;
 cam.transform.position=new Vector3(4.01f+k*2.94f,3.47f,16.45f+.23f*k);
 cam.transform.LookAt(new Vector3(6.76f+k*.83f,3.95f,19.94f));}
 float a=(-55+14*Mathf.Sin(t*.085f))*Mathf.Deg2Rad;
 float b=(36+5.04f*Mathf.Sin(t*.0612f))*Mathf.Deg2Rad;
 Shader.SetGlobalVector("_Dawn",new Vector4(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Cos(a)*Mathf.Cos(b),1));
 tide.Advance(t);
 cam.Render();RenderTexture.active=rt;tex.ReadPixels(new Rect(0,0,1280,720),0,0,false);
 File.WriteAllBytes(dir+"/"+i.ToString("D3")+".jpg",tex.EncodeToJPG(95));RenderTexture.active=null;}
 cam.targetTexture=null;rt.Release();
 }
 public static void Package(){Garden.Build();Film();}
}
