using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

/// <summary>Lore overlay from Hud.uxml. Computer calls Show(title, body).</summary>
[RequireComponent(typeof(UIDocument))]
public class LoreScreen : MonoBehaviour
{
    private static int _lastClosedFrame = -1;

    public static bool IsOpen { get; private set; }

    /// <summary>True on the frame the screen closed, so Escape doesn't also open the pause menu.</summary>
    public static bool ClosedThisFrame => _lastClosedFrame == Time.frameCount;

    private VisualElement _screen;
    private Label _title;
    private Label _body;

    private void OnEnable() {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _screen = root.Q<VisualElement>("lore-screen");
        _title = root.Q<Label>("lore-title");
        _body = root.Q<Label>("lore-body");
        root.Q<Button>("lore-close-button").clicked += Close;

        _screen.AddToClassList("hidden");
        IsOpen = false;
    }

    private void OnDisable() {
        if (IsOpen) Close();
    }

    private void Update() {
        if (IsOpen && Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Close();
    }

    public void Show(string title, string body) {
        if (IsOpen) return;

        _title.text = title;
        _body.text = body;
        _screen.RemoveFromClassList("hidden");

        IsOpen = true;
        UiMode.Set(true);
    }

    public void Close() {
        if (!IsOpen) return;

        _screen.AddToClassList("hidden");

        IsOpen = false;
        _lastClosedFrame = Time.frameCount;
        UiMode.Set(false);
    }
}