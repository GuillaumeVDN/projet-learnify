using UnityEngine;
using UnityEngine.UI;
using VRSimulation;

public class VRSettingsManager : MonoBehaviour {
    
    private static VRSettingsManager _instance;
    public static VRSettingsManager INST {
        get {
            if (_instance == null) _instance = FindObjectOfType<VRSettingsManager>();
            return _instance;
        }
    }

    [Header("Active simulation")]
    [SerializeField] public VRSimulationEnum ActiveSimulation;

    [Header("Elements")]
    [SerializeField] public Transform ElementsContainer;
    [SerializeField] public GameObject ArrowTargetGrabPrefab;
    [SerializeField] public GameObject ArrowHeadPrefab;
    [SerializeField] public GameObject ArrowBodyPrefab;
    [SerializeField] public Material MaterialRenderedMesh;

    [Header("UI")]
    [SerializeField] public Canvas UI;
    [SerializeField] public GameObject UIModalParamSliders;
    [SerializeField] public float UIModalParamSlidersOffsetY = -50f;
    [SerializeField] public GameObject UIFlowButtons;
    [SerializeField] public Button UIFlowButtonLaunch;
    [SerializeField] public Button UIButtonReset;
    [SerializeField] public GameObject UISliderPrefab;
}
