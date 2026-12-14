using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using System.IO;
public static class Preview {
 const string scene="Assets/Scenes/Prism.unity";
 [InitializeOnLoadMethod] static void Welcome(){
 if(Application.isBatchMode)return;
 EditorApplication.delayCall+=()=>{
 if(!File.Exists(scene)||SessionState.GetBool("PrismVisit",false))return;
 SessionState.SetBool("PrismVisit",true);
 var current=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
 if(!current.isDirty&&(current.path==""||current.path=="Assets/Scenes/SampleScene.unity"))EditorSceneManager.OpenScene(scene);
 };}
 public static void Check(){Render();Measure.Run();}
 public static void Release(){Run();Garden.Build();}
 public static void Run(){
 try { Garden.Bake(); }
 finally { if(File.Exists(scene))Render(); }
 }
 public static void Render(){
 EditorSceneManager.OpenScene(scene); var cam=Camera.main;
 var rt=new RenderTexture(1600,900,24);cam.targetTexture=rt;
 var tex=new Texture2D(rt.width,rt.height,TextureFormat.RGB24,false);
 void Shot(string name){
 cam.Render();cam.Render();RenderTexture.active=rt;
 tex.ReadPixels(new Rect(0,0,rt.width,rt.height),0,0);tex.Apply();
 File.WriteAllBytes("../"+name+".png",tex.EncodeToPNG());RenderTexture.active=null;}
 Shader.SetGlobalFloat("_NightClock",.34f);Shot("Vista");cam.fieldOfView=65;cam.transform.position=new Vector3(0,1.6f,-9);cam.transform.LookAt(new Vector3(0,2.8f,0));Shot("Pavilion");
 cam.transform.position=new Vector3(-3,3.065f,-34);cam.transform.rotation=Quaternion.Euler(-6,8.5f,0);Shot("FirstPerson");
 cam.transform.position=new Vector3(-3.16f,2.24f,-31.25f);cam.transform.LookAt(new Vector3(-4.72f,1.98f,-30.35f));Shot("Blossom");
 cam.transform.position=new Vector3(6,3.43f,15.1f);cam.transform.LookAt(new Vector3(8.5f,4,23));Shot("Gallery");
 cam.transform.position=new Vector3(-9,1.66f,0);cam.transform.LookAt(new Vector3(-27,0,0));Shot("West");
 cam.transform.position=new Vector3(4.61f,3.42f,17.87f);cam.transform.LookAt(new Vector3(5.68f,3.57f,19.46f));Shot("Detail");
 cam.transform.position=new Vector3(-2.5f,2.56f,-26.18f);cam.transform.LookAt(new Vector3(0,-2,-18));Shot("Cloudwalk");
 cam.transform.position=new Vector3(-12,1.8f,1.2f);cam.transform.LookAt(new Vector3(-15,-3.5f,6));Shot("Undercloud");
 cam.fieldOfView=65;cam.transform.position=new Vector3(9,4.35f,41);cam.transform.LookAt(new Vector3(8.32f,4.36f,49));Shot("Cave");
 cam.transform.position=new Vector3(9,4.35f,53.2f);cam.transform.LookAt(new Vector3(9,5.25f,70));Shot("Ravine");
 cam.transform.position=new Vector3(9,5.9f,71);cam.transform.LookAt(new Vector3(9,6.6f,91));Shot("Spire");
 cam.transform.position=new Vector3(9,7.44f,102);cam.transform.rotation=Quaternion.Euler(-21,0,0);Shot("Perseids");
 cam.transform.position=new Vector3(28,8.21f,102);cam.transform.LookAt(new Vector3(36,10,102));Shot("Orrery");
 cam.transform.position=new Vector3(56,39,-48);cam.transform.LookAt(new Vector3(7,2,33));cam.fieldOfView=52;Shot("Atlas");
 cam.targetTexture=null;rt.Release();}
}
