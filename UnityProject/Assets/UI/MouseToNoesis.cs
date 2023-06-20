using UnityEngine;
using Noesis;

public class MouseToNoesis : MonoBehaviour {

    [SerializeField] private NoesisView noesisView;
    [SerializeField] private Camera uiCamera;
    [SerializeField] private RenderTexture uiTexture;

    private void Update() {
        var ray = uiCamera.ScreenPointToRay(Input.mousePosition);
        if (Physics.Raycast(ray, out var hit)) {
            var pixelUV = hit.textureCoord;
            pixelUV.x *= uiTexture.width;
            pixelUV.y *= uiTexture.height;

            var x = (int) pixelUV.x;
            var y = (int) pixelUV.y;

            y = uiTexture.height - y;  // top left origin

            noesisView.MouseMove(x, y);
            
            for (var i = 0; i < 2; i++) {
                if (Input.GetMouseButtonDown(i))
                    noesisView.MouseButtonDown(x, y, (MouseButton) i);
                if (Input.GetMouseButtonUp(i))
                    noesisView.MouseButtonUp(x, y, (MouseButton) i);
            }
        }
    }
}
