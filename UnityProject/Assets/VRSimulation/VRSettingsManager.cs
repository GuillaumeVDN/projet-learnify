using UnityEngine;

public class VRSettingsManager : MonoBehaviour {
    
    private static VRSettingsManager _instance;
    public static VRSettingsManager INST {
        get {
            if (_instance == null) _instance = FindObjectOfType<VRSettingsManager>();
            return _instance;
        }
    }

    [Header("Elements")]
    [SerializeField] public Transform ElementsContainer;
    [SerializeField] public GameObject ArrowTargetGrabPrefab;
    [SerializeField] public GameObject ArrowPrefab;
        
    [Header("UI")]
    [SerializeField] public Canvas UI;
    [SerializeField] public GameObject UIModalParamSliders;
    [SerializeField] public float UIModalParamSlidersOffsetY = -50f;
    [SerializeField] public GameObject UISliderPrefab;

}
