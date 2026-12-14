using UnityEngine;
using UnityEngine.InputSystem;

public class Nightfall : MonoBehaviour {
    public Camera eyes;
    readonly System.Random random = new System.Random();
    float next;
    void Schedule(float t) => next = t + 45f + 45f * (float)random.NextDouble();
    void OnEnable(){
        Shader.SetGlobalVector("_Perseids",Vector4.zero);
        Schedule(Time.timeSinceLevelLoad);
    }
    void LateUpdate(){
        float t=Time.timeSinceLevelLoad;
        Tick(t,Keyboard.current?.mKey.wasPressedThisFrame==true);
    }
    public void Tick(float t,bool manual){
        if(manual || t>=next){
            float yaw=eyes.transform.eulerAngles.y*Mathf.Deg2Rad;
            if(!manual) yaw+=((float)random.NextDouble()-.5f)*1.2f;
            float elevation=manual?0:((float)random.NextDouble()-.4f)*.29f;
            Shader.SetGlobalVector("_Perseids",new Vector4(t,yaw,elevation,manual?1:2));
            Schedule(t);
        }
        Shader.SetGlobalFloat("_NightClock",t);
    }
    void OnDisable(){Shader.SetGlobalFloat("_NightClock",0);Shader.SetGlobalVector("_Perseids",Vector4.zero);}
}
