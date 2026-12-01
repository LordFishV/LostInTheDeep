using UnityEngine;

/// <summary>One place that decides time scale and cursor state when a UI screen opens or closes.</summary>
public static class UiMode
{
    public static void Set(bool uiOpen, bool freezeTime = true) {
        Time.timeScale = uiOpen && freezeTime ? 0f : 1f;
        Cursor.lockState = uiOpen ? CursorLockMode.None : CursorLockMode.Locked;
        Cursor.visible = uiOpen;
    }
}