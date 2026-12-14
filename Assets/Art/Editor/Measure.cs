using UnityEngine;
using UnityEditor.SceneManagement;
using System.Diagnostics;
using System;
using V=UnityEngine.Vector3;
public static class Measure {
 public static void Run(){Sweep(false);Sweep(true);}
 static void Sweep(bool extended){
 EditorSceneManager.OpenScene("Assets/Scenes/Prism.unity");
 var cam=Camera.main;cam.fieldOfView=64;
 var rt=new RenderTexture(1280,720,24);cam.targetTexture=rt;
 var tex=new Texture2D(1,1,TextureFormat.RGBA32,false);
 var times=new double[120];int tris=0;
 foreach(var mf in UnityEngine.Object.FindObjectsByType<MeshFilter>()){
 var mesh=mf.sharedMesh;
 for(int s=0;s<mesh.subMeshCount;s++)tris+=(int)mesh.GetIndexCount(s)/3;}
 for(int i=-20;i<120;i++){
 float t=(i+120)%120/120f;
 cam.transform.position=new V(Mathf.Lerp(-3,6,t),2+.8f*Mathf.Cos(t*6),-34+55*t);
 cam.transform.rotation=Quaternion.Euler(8*Mathf.Cos(6*t),12-75*Mathf.Sin(8*t),0);
 if(extended){
     float z=26+t*82;
     cam.transform.position=new V(9+Mathf.Sin(11*t)*.52f,3.61f+Mathf.Clamp01((z-30)/62)*3.85f,z);
     cam.transform.rotation=Quaternion.Euler(8*Mathf.Cos(t*12)-7,23*Mathf.Sin(t*6),0);
 }
 Shader.SetGlobalFloat("_NightClock",t*5);
 var timer=Stopwatch.StartNew();cam.Render();RenderTexture.active=rt;
 tex.ReadPixels(new Rect(1,1,1,1),0,0,false);RenderTexture.active=null;
 if(i>=0)times[i]=timer.Elapsed.TotalMilliseconds;
 }
 Array.Sort(times);UnityEngine.Debug.Log($"MEASURE extended={extended} tris={tris} median={times[59]:F2} p95={times[113]:F2} max={times[119]:F2}");
 cam.targetTexture=null;rt.Release();
 }
}
