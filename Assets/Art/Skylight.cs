using UnityEngine;
public class Skylight: MonoBehaviour {
    [Range(-180,180)] public float bearing=-55;
    [Range(10,85)] public float elevation=36;
    [Range(0,28)] public float arc=14;
    void Update(){
        float time=Time.time*.085f;
        float a=(bearing+arc*Mathf.Sin(time))*Mathf.Deg2Rad;
        float b=(elevation+arc*.36f*Mathf.Sin(time*.72f))*Mathf.Deg2Rad;
        Shader.SetGlobalVector("_Dawn",new Vector4(Mathf.Sin(a)*Mathf.Cos(b),Mathf.Sin(b),Mathf.Cos(a)*Mathf.Cos(b),1));
    }
    void OnDisable(){Shader.SetGlobalVector("_Dawn",Vector4.zero);}
}
