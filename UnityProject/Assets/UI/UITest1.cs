using UnityEngine;
using Noesis;

    public class UITest1 : MonoBehaviour {

    /**
     * "StartCommand" is referenced as a string in the XAML Button component, and is a property
     * because Noesis needs a public read-only property. That's why we define a backing field
     * named "StartCommandEditor" for the Unity editor, because it can't serialize properties.
     *
     * We will then link this "StartCommandEditor" field to the "OnClickStart" method below when
     * adding this script to the camera in the Unity scene (below the NoesisView component).
     *
     * So "StartCommandEditor" is to bind the command in the Unity Editor, and "StartCommand" is
     * to be able to reference it in the XAML file.
     */
    
    public NoesisEventCommand StartCommandEditor;
    public NoesisEventCommand StartCommand => StartCommandEditor;

    public NoesisEventCommand StartTestCommandEditor;
    public NoesisEventCommand StartTestCommand => StartTestCommandEditor;

    private void Start() {
        var view = GetComponent<NoesisView>();
        view.Content.DataContext = this;  // set this script instance as the backing code file for Prototype1.xaml
    }
    public void OnClickStart(object parameter) {
      
        Debug.Log("text");
        
    }

    // public void OnClickTestStart(object parameter) {
    //     Debug.Log("Change Test");
        
    // }
  


}


