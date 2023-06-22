using UnityEngine;
using VRSimulation;

public class VRSimulationManager : MonoBehaviour {
    
    private static VRSimulationManager _instance;
    public static VRSimulationManager INST {
        get {
            if (_instance == null) _instance = FindObjectOfType<VRSimulationManager>();
            return _instance;
        }
    }

    public ActiveSimulation ActiveSimulation { get; private set; }
    
    public void ResetActiveSimulation() {
        if (ActiveSimulation) 
            Destroy(ActiveSimulation.gameObject);
        ActiveSimulation = new GameObject("ActiveSimulation").AddComponent<ActiveSimulation>();
    }
}
