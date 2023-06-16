using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.OpenXR.Samples.ControllerSample;

public class TestInput : ActionToControl {
    
    protected override void OnActionPerformed(InputAction.CallbackContext ctx) => UpdateValue(ctx);
    protected override void OnActionStarted(InputAction.CallbackContext ctx) => UpdateValue(ctx);
    protected override void OnActionCanceled(InputAction.CallbackContext ctx) => UpdateValue(ctx);

    private void UpdateValue(InputAction.CallbackContext ctx) {
        Debug.Log("Hello, found :");
        Debug.Log(ctx.ReadValueAsObject());
    }

    protected override void OnActionBound() {
        Debug.Log("Hello? bound action");
    }
}
