using UnityEngine;

public class DisableVRCamera : MonoBehaviour {

    private void Start() {
        GetComponent<Camera>().stereoTargetEye = StereoTargetEyeMask.None;
    }
    
}
