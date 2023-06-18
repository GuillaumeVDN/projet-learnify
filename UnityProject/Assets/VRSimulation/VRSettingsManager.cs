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
    
    [Space(10)]
    [SerializeField] public GameObject ArrowTargetGrabPrefab;
    [SerializeField] public GameObject ArrowHeadPrefab;
    [SerializeField] public GameObject ArrowBodyPrefab;
    
    [Space(10)]
    [SerializeField] public Material MaterialRenderedMesh;

    [Header("UI")]
    [SerializeField] public Canvas UI;
    
    [Space(10)]
    [SerializeField] public GameObject UIModalParamSliders;
    [SerializeField] public float UIModalParamSlidersOffsetY = -50f;
    [SerializeField] public GameObject UISliderPrefab;

}
