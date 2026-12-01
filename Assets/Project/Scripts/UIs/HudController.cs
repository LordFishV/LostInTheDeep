using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Drives Hud.uxml. It listens to events, and only the prompt position updates per frame.</summary>
[RequireComponent(typeof(UIDocument))]
public class HudController : MonoBehaviour
{
    [SerializeField] private PlayerHealth _health;
    [SerializeField] private PlayerWallet _wallet;
    [SerializeField] private PlayerHiding _hiding;
    [SerializeField] private PlayerInteractor _interactor;
    [SerializeField] private Camera _camera; // leave empty to use Camera.main
    [SerializeField] private Vector3 _promptWorldOffset = new Vector3(0f, 1f, 0f); // raises the prompt above the object
    [SerializeField] private string _interactKeyLabel = "E";

    private VisualElement _healthRow;
    private VisualElement _promptWrap;
    private VisualElement _statusWrap;
    private Label _scrapLabel;
    private Label _promptKey;
    private Label _statusLabel;
    private IInteractable _target;        // what the interactor is hovering
    private IInteractable _promptSource;  // what the prompt is drawn over

    // Query in OnEnable. Keep this component BELOW the UIDocument on the GameObject.
    private void OnEnable()
    {
        VisualElement root = GetComponent<UIDocument>().rootVisualElement;

        _healthRow = root.Q<VisualElement>("health-row");
        _promptWrap = root.Q<VisualElement>("prompt-wrap");
        _statusWrap = root.Q<VisualElement>("status-wrap");
        _scrapLabel = root.Q<Label>("scrap-label");
        _promptKey = root.Q<Label>("prompt-key");
        _statusLabel = root.Q<Label>("status-label");

        _promptKey.text = _interactKeyLabel;

        _health.HealthChanged += RefreshHealth;
        _wallet.ScrapChanged += RefreshScrap;
        _hiding.HiddenChanged += RefreshHiding;
        _interactor.TargetChanged += RefreshPrompt;
    }

    private void OnDisable()
    {
        _health.HealthChanged -= RefreshHealth;
        _wallet.ScrapChanged -= RefreshScrap;
        _hiding.HiddenChanged -= RefreshHiding;
        _interactor.TargetChanged -= RefreshPrompt;
    }

    // Start, not OnEnable: the player components set their values in Awake,
    // and Awake order against this script is not guaranteed.
    private void Start()
    {
        if (_camera == null) _camera = Camera.main;
        if (_camera == null) Debug.LogWarning("HudController has no camera. Tag one MainCamera or assign it.", this);

        RefreshHealth(_health.Health);
        RefreshScrap(_wallet.Scrap);
        RefreshHiding(_hiding.IsHidden);
        RefreshPrompt(null);
    }

    // After the camera has moved this frame, so the prompt doesn't lag behind the object.
    private void LateUpdate() => UpdatePromptPosition();

    private void RefreshHealth(int current)
    {
        _healthRow.Clear();
        for (int i = 0; i < _health.MaxHealth; i++)
        {
            VisualElement pip = new VisualElement();
            pip.AddToClassList("hud-pip");
            pip.EnableInClassList("hud-pip--empty", i >= current);
            pip.pickingMode = PickingMode.Ignore;
            _healthRow.Add(pip);
        }
    }

    private void RefreshScrap(int scrap)
    {
        _scrapLabel.text = $"SCRAP  {scrap} / {_wallet.MaxScrap}";
    }

    private void RefreshHiding(bool isHidden)
    {
        _statusWrap.EnableInClassList("hidden", !isHidden);

        if (isHidden)
        {
            _statusLabel.text = _hiding.EffectiveVisibility switch
            {
                HidingVisibility.Invisible => "HIDDEN",
                HidingVisibility.PartiallyVisible => "PARTLY VISIBLE",
                _ => "EXPOSED" // seen entering, or an open hiding spot
            };
        }

        RefreshPrompt(_target); // while hidden the badge is drawn over the hiding spot
    }

    private void RefreshPrompt(IInteractable target)
    {
        _target = target;

        IInteractable source = _hiding.IsHidden ? (IInteractable)_hiding.CurrentSpot : target;
        bool show = source != null; // just the key badge: over the target, or over the hiding spot while hidden

        _promptSource = show ? source : null;
        _promptWrap.EnableInClassList("hidden", !show);

        if (show)
            UpdatePromptPosition();
    }

    private void UpdatePromptPosition()
    {
        if (_promptSource == null || _camera == null || _promptWrap.panel == null) return;

        // Interfaces bypass Unity's null check, so test the underlying object.
        // A collected pickup can be destroyed before the interactor notices.
        if (_promptSource is UnityEngine.Object unityObject && unityObject == null)
        {
            _promptSource = null;
            _promptWrap.AddToClassList("hidden");
            return;
        }

        Vector3 world = _promptSource.PromptWorldPosition + _promptWorldOffset;

        bool inFront = _camera.WorldToViewportPoint(world).z > 0f;
        _promptWrap.style.visibility = inFront ? Visibility.Visible : Visibility.Hidden;
        if (!inFront) return;

        // Converts world to panel coordinates, accounting for the panel's scale mode.
        Vector2 panelPosition = RuntimePanelUtils.CameraTransformWorldToPanel(_promptWrap.panel, world, _camera);
        _promptWrap.style.left = panelPosition.x;
        _promptWrap.style.top = panelPosition.y;
    }
}