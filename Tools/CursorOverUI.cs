using static UnityEngine.EventSystems.EventSystem;
using static UnityEngine.Input;

public static class CursorOverUI
{
    
    public static bool IsCursorHoveringOverUI() =>
        current != null &&
        (touchCount > 0
            ? current.IsPointerOverGameObject(GetTouch(0).fingerId)
            : current.IsPointerOverGameObject());
}