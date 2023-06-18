using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using VRSimulation.Elements;
using VRSimulation.Parameter;
using VRSimulation.Render;

public class TestElementFunction2V : MonoBehaviour {
    
    [SerializeField] private string formula;
    [SerializeField] private float MinX;
    [SerializeField] private float MaxX;
    [SerializeField] private float MinY;
    [SerializeField] private float MaxY;

    void Start() {
        ParamFloat minX = new ParamFloat(MinX);
        ParamFloat maxX = new ParamFloat(MaxX);
        ParamFloat minY = new ParamFloat(MinY);
        ParamFloat maxY = new ParamFloat(MaxY);
        Dictionary<char, ParamFloat> functionParameters = new Dictionary<char, ParamFloat>();
        functionParameters.Add('a', new ParamFloat(1f));
        ParamVector3 origin = new ParamVector3(Vector3.zero);
        ElementFunction2V elementFunction2V = new ElementFunction2V("Test", origin, minX, maxX, minY, maxY, functionParameters, formula);

        RenderedObject renderedObject = elementFunction2V.BuildRendered();

        renderedObject.Create(Vector3.zero);
    }
    
    void Update() {
        
    }
}
