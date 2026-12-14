using UnityEngine;

[DefaultExecutionOrder(-100)]
public class Tide : MonoBehaviour {
    public Transform[] steps;
    public Vector3[] anchors;
    public CharacterController walker;
    public Vector3 Offset(int i,float t){
        bool west=i>=7&&i<14||i>=31;
        float idx=i%7, phase=1.13f*t+idx*.72f+(west?1.2f:0);
        float edge=i>=14?.69f:idx==0||idx==6?.38f:1;
        float wave=(west?.136f:.084f)*Mathf.Sin(phase)+.012f*Mathf.Sin(.53f*t-idx*.22f);
        return Vector3.up*(wave*edge)+(west?Vector3.forward:Vector3.right)*(.048f*Mathf.Cos(phase*.71f)*edge);
    }
    public void Advance(float time){
        Vector3 feet=walker.transform.position;
        int rider=-1;float nearest=1.27f;
        for(int i=0;i<steps.Length;i++){
            Vector3 q=feet-steps[i].position;
            if(q.y<-.045f||q.y>.073f)continue;
            float r=q.x*q.x+q.z*q.z;
            if(r<nearest){rider=i;nearest=r;}
        }
        Vector3 ride=Vector3.zero;
        for(int i=0;i<steps.Length;i++){
            Vector3 next=anchors[i]+Offset(i,time);
            if(i==rider)ride=next-steps[i].position;
            steps[i].position=next;
        }
        Physics.SyncTransforms();
        if(rider>=0&&walker.enabled)walker.Move(ride);
    }
    void Update(){Advance(Time.time);}
}
