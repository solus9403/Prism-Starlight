using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Stroll : MonoBehaviour {
    [Range(1.4f,1.85f)] public float eyeHeight=1.64f;
    [Range(0,1)] public float motion=.78f;
    public float walkSpeed=1.85f, runSpeed=4.35f, sensitivity=.092f;
    CharacterController body;
    Camera lens;
    Transform eye;
    Vector3 home,velocity;
    float tilt,yaw,speedY,phase,weight,cameraY,damping,landing;
    bool vista,still;
    void Awake(){
        body=GetComponent<CharacterController>();
        lens=GetComponentInChildren<Camera>();eye=lens.transform;
        home=transform.position;ResetWalk();View();
    }
    void ResetWalk(){
        body.enabled=false;transform.position=home;body.enabled=true;
        speedY=phase=weight=damping=landing=0;velocity=Vector3.zero;
        yaw=8.5f;tilt=-6;transform.rotation=Quaternion.Euler(0,yaw,0);
        cameraY=home.y;vista=false;
    }
    readonly Vector3[] stops={
        new Vector3(-3,1.44f,-34),new Vector3(0,.67f,0),new Vector3(9,2f,26),
        new Vector3(9,2.79f,41),new Vector3(9,4.31f,71),new Vector3(9,5.89f,102),new Vector3(32,6.8f,102)};
    int checkpoint;
    void Travel(int zone){
        ResetWalk();body.enabled=false;transform.position=stops[zone];body.enabled=true;
        checkpoint=zone;cameraY=transform.position.y;
        yaw=zone==0?8.5f:zone==6?90:zone==1?28:0;
        tilt=zone==5?-21:zone==0?-6:zone==3?0:6;
        transform.rotation=Quaternion.Euler(0,yaw,0);
    }
    void View(){
        if(vista){
            eye.position=new Vector3(10,7.35f,-43);eye.rotation=Quaternion.Euler(9.2f,-13,0);
            lens.fieldOfView=32;return;
        }
        float amount=still?0:motion;
        float side=Mathf.Sin(phase)*weight*amount;
        float up=-Mathf.Cos(2*phase)*weight*amount;
        float breath=Mathf.Sin(Time.time*1.48f)*.003f*(1-weight)*amount;
        eye.localPosition=new Vector3(side*.023f,eyeHeight+cameraY-transform.position.y+up*.024f+breath-landing*amount,0);
        eye.localRotation=Quaternion.Euler(tilt-up*.22f,0,side*.48f);
        lens.fieldOfView=64+Mathf.Clamp01((velocity.magnitude-walkSpeed)/(runSpeed-walkSpeed))*3*amount;
    }
    void Update(){
        var k=Keyboard.current;var m=Mouse.current;if(k==null)return;
        if(k.escapeKey.wasPressedThisFrame)Cursor.lockState=CursorLockMode.None;
        bool click=m!=null&&m.leftButton.wasPressedThisFrame;
        if(click){Cursor.lockState=CursorLockMode.Locked;vista=false;}
        if(k.vKey.wasPressedThisFrame)vista=!vista;
        if(k.rKey.wasPressedThisFrame)Travel(0);
        for(int i=0;i<7;i++)if(k[(Key)((int)Key.Digit1+i)].wasPressedThisFrame)Travel(i);
        if(k.hKey.wasPressedThisFrame)still=!still;
        float x=(k.dKey.isPressed||k.rightArrowKey.isPressed?1:0)-(k.aKey.isPressed||k.leftArrowKey.isPressed?1:0);
        float z=(k.wKey.isPressed||k.upArrowKey.isPressed?1:0)-(k.sKey.isPressed||k.downArrowKey.isPressed?1:0);
        if(x!=0||z!=0)vista=false;
        if(vista){velocity=Vector3.zero;View();return;}
        if(!click&&m!=null&&Cursor.lockState==CursorLockMode.Locked){
            Vector2 delta=m.delta.ReadValue();yaw+=delta.x*sensitivity;tilt=Mathf.Clamp(tilt-delta.y*sensitivity,-84,84);
        }
        transform.rotation=Quaternion.Euler(0,yaw,0);
        float dt=Mathf.Min(Time.deltaTime,.075f);
        Vector3 wish=transform.TransformDirection(new Vector3(x,0,z).normalized)*(k.leftShiftKey.isPressed?runSpeed:walkSpeed);
        velocity=Vector3.MoveTowards(velocity,wish,(wish.sqrMagnitude>0?8:13)*dt);
        if(body.isGrounded)speedY=k.spaceKey.wasPressedThisFrame?5.15f:-2;
        speedY-=17*dt;
        var before=transform.position;
        body.Move((velocity+Vector3.up*speedY)*dt);
        if(body.isGrounded)for(int i=0;i<7;i++)if((transform.position-stops[i]).sqrMagnitude<9)checkpoint=i;
        if(transform.position.y< -5){Travel(checkpoint);View();return;}
        var shift=transform.position-before;shift.y=0;
        float distance=shift.magnitude;
        phase+=distance*Mathf.PI/Mathf.Lerp(.77f,1.32f,Mathf.InverseLerp(walkSpeed,runSpeed,velocity.magnitude));
        weight=Mathf.MoveTowards(weight,body.isGrounded?Mathf.Clamp01(distance/Mathf.Max(.001f,dt*walkSpeed)):0,dt*5);
        landing=Mathf.MoveTowards(landing,0,.33f*dt);
        if(body.isGrounded&&speedY< -4.8f)landing=.046f;
        cameraY=Mathf.SmoothDamp(cameraY,transform.position.y,ref damping,.114f,20,dt);
        View();
    }
}
