using UnityEngine;

// A damped angular spring under wind and a passing visitor's wake.
public class Pendant : MonoBehaviour {
    public Transform visitor;
    Vector3 last;
    Vector2 angle, rate;
    float phase;
    void Start(){phase=transform.position.x*.65f+transform.position.z*.27f;last=visitor.position;}
    void LateUpdate(){
        float dt=Mathf.Min(Time.deltaTime,.05f);if(dt<=0)return;
        var p=visitor.position;
        var r=p-transform.position;
        var speed=Vector3.ClampMagnitude((p-last)/dt,4);last=p;
        float breeze=Mathf.Sin(Time.time*1.1f-phase)+.36f*Mathf.Sin(Time.time*2.31f+transform.position.z*2.24f);
        float pass=Mathf.Clamp01(1-(r.x*r.x+r.z*r.z)/7.5f);
        var aim=new Vector2(-.58f,1.62f)*breeze+new Vector2(-speed.z,speed.x)*(pass*1.45f);
        rate+=((aim-angle)*15-3.65f*rate)*dt;
        angle+=rate*dt;
        transform.localRotation=Quaternion.Euler(angle.x,0,angle.y);
    }
}
