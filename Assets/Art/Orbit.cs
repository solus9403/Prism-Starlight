using UnityEngine;
public class Orbit : MonoBehaviour {
    public void Spin(float seconds) {
        transform.localRotation=Quaternion.Euler(7*Mathf.Sin(seconds*.35f),seconds*9,0);
    }
    void Update()=>Spin(Time.timeSinceLevelLoad);
}
