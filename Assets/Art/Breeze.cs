using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

[DefaultExecutionOrder(100)]
public class Breeze:MonoBehaviour {
    static readonly int Visitor=Shader.PropertyToID("_Visitor");
    static readonly int Wake=Shader.PropertyToID("_Wake");
    UniversalRenderPipelineAsset pipe;
    Vector3 previous, trail;
    float original, elapsed, moving, cooldown;
    int frames;
    float ceiling=1;
    bool adaptive=true;
    void Start(){
        previous=trail=transform.position;
        pipe=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        if(pipe==null||Application.isEditor)return;
        original=pipe.renderScale;
        QualitySettings.vSyncCount=1;
        pipe.renderScale=Mathf.Clamp(1800f/Screen.width,.58f,1);
        cooldown=2;
    }
    void LateUpdate(){
        var p=transform.position;
        float dt=Time.unscaledDeltaTime;
        float speed=(p-previous).magnitude/Mathf.Max(dt,.001f);
        if(speed>12)trail=p;
        moving=Mathf.Lerp(moving,Mathf.Min(1,speed*.48f),1-Mathf.Exp(-dt*7));
        trail=Vector3.Lerp(trail,p,1-Mathf.Exp(-dt*3.4f));
        Shader.SetGlobalVector(Visitor,new Vector4(p.x,p.y,p.z,moving));
        Shader.SetGlobalVector(Wake,trail);
        previous=p;
        if(pipe==null||Application.isEditor)return;
        if(UnityEngine.InputSystem.Keyboard.current?.fKey.wasPressedThisFrame==true){
            adaptive=!adaptive; ceiling=1;pipe.renderScale=adaptive?Mathf.Clamp(1800f/Screen.width,.58f,1):1;
            frames=0;elapsed=0;cooldown=2;}
        if(!adaptive||!Application.isFocused||dt>.22f)return;
        if(cooldown>0){cooldown-=dt;return;}
        elapsed+=dt;frames++;
        if(elapsed<1.5f)return;
        float avg=elapsed/frames;float scale=pipe.renderScale;
        float next=Mathf.Clamp(scale+(avg>.021f?-.07f:avg<.01715f?.04f:0),.58f,1);
        if(next<scale)ceiling=Mathf.Min(ceiling,scale-.02f);
        if(next>scale)next=Mathf.Min(next,ceiling);
        if(Mathf.Abs(scale-next)>.01f){pipe.renderScale=next;cooldown=next>scale?5:2;}
        frames=0;elapsed=0;
    }
    void OnDisable(){if(original>0&&pipe!=null)pipe.renderScale=original;}
}
