using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class PlacementInput : MonoBehaviour
{
    private readonly List<RaycastResult> uiHits = new();

    public bool WasConfirmationPressed()
    {
        var eventSystem = EventSystem.current;
        if (eventSystem == null)
            return false;

        var pointer = new PointerEventData(eventSystem);
#if UNITY_EDITOR
        var mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame)
            return false;
        pointer.position = mouse.position.ReadValue();
        pointer.pointerId = -1;
#elif UNITY_ANDROID
        var screen = Touchscreen.current;
        if (screen == null || !screen.primaryTouch.press.wasPressedThisFrame)
            return false;
        pointer.position = screen.primaryTouch.position.ReadValue();
        pointer.pointerId = screen.primaryTouch.touchId.ReadValue();
#else
        return false;
#endif
        // Hit-test the press directly so the result does not depend on UI update order.
        eventSystem.RaycastAll(pointer, uiHits);
        foreach (var hit in uiHits)
            if (hit.module is GraphicRaycaster)
                return false;

        return true;
    }
}
