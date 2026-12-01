using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugManager;

/// <summary>Drives GameMenu.uxml: main menu, settings, pause and game over screens.</summary>
[RequireComponent(typeof(UIDocument))]
public class MenuController : MonoBehaviour
{
    private const string VolumeKey = "MasterVolume";

    // Names of the screens in GameMenu.uxml.
    private static readonly string[] ScreenNames = {
        "start-menu", "settings-menu", "graphics-menu", "audio-menu",
        "exit-menu", "pause-menu", "death-menu"
    };

    [Header("Scene Settings")]
    [SerializeField] private string _mainMenuScene = "MainMenu";
    [SerializeField] private string _mainLevelScene = "MainLevel";

    [Header("Level scene only")]
    [SerializeField] private PlayerHealth _playerHealth; // leave empty in the main menu scene

    private VisualElement _root;
    private readonly Dictionary<string, VisualElement> _screens = new Dictionary<string, VisualElement>();
    private readonly Stack<string> _history = new Stack<string>(); // lets Back return to wherever you came from
    private bool _isMainMenu;
    private bool _isPaused;
    private bool _isDead;
    private string _current;

    // Query in OnEnable, not Awake: the UIDocument builds its tree in its own OnEnable.
    // Keep this component BELOW the UIDocument component on the GameObject.
    private void OnEnable()
    {
        _root = GetComponent<UIDocument>().rootVisualElement;
        _isMainMenu = SceneManager.GetActiveScene().name == _mainMenuScene;
        _isPaused = false;
        _isDead = false;

        _screens.Clear();
        _history.Clear();
        foreach (string screenName in ScreenNames)
        {
            VisualElement screen = _root.Q<VisualElement>(screenName);
            if (screen == null)
            {
                Debug.LogError($"Screen '{screenName}' is missing from the UXML.", this);
                continue;
            }
            _screens.Add(screenName, screen);
        }

        BindButtons();
        BindSettings();

        if (_playerHealth != null)
            _playerHealth.Died += ShowDeathMenu;

        if (_isMainMenu)
        {
            Display("start-menu");
            UiMode.Set(true, freezeTime: false);
        }
        else
        {
            CloseAll();
            UiMode.Set(false);
        }
    }

    private void OnDisable()
    {
        if (_playerHealth != null)
            _playerHealth.Died -= ShowDeathMenu;
    }

    private void Update()
    {
        if (_isMainMenu || _isDead || !PausePressed()) return;

        // The lore screen uses Escape too. Ignore the press that just closed it.
        if (LoreScreen.IsOpen || LoreScreen.ClosedThisFrame) return;

        if (!_isPaused)
            Pause();
        else if (_history.Count > 0)
            Back();          // inside Settings: go back to the pause menu
        else
            ResumeGame();
    }

    // ---------- Wiring ----------

    private void BindButtons()
    {
        // Start menu
        Bind("new-game-button", StartNewGame);
        Bind("continue-button", Continue);
        Bind("settings-button", () => Open("settings-menu"));
        Bind("quit-button", () => Open("exit-menu"));

        // Exit confirmation
        Bind("confirm-exit-button", QuitGame);
        Bind("cancel-exit-button", Back);

        // Settings
        Bind("graphics-button", () => Open("graphics-menu"));
        Bind("audio-button", () => Open("audio-menu"));
        Bind("settings-back-button", Back);
        Bind("graphics-back-button", Back);
        Bind("audio-back-button", Back);

        // Pause
        Bind("resume-button", ResumeGame);
        Bind("pause-settings-button", () => Open("settings-menu"));
        Bind("pause-menu-button", ReturnToMainMenu);

        // Game over
        Bind("restart-button", RestartGame);
        Bind("death-menu-button", ReturnToMainMenu);

        _root.Q<Button>("continue-button")?.SetEnabled(HasSave());
    }

    private void Bind(string buttonName, Action action)
    {
        Button button = _root.Q<Button>(buttonName);
        if (button == null)
        {
            Debug.LogWarning($"Button '{buttonName}' is missing from the UXML.", this);
            return;
        }
        button.clicked += action;
    }

    private void BindSettings()
    {
        Slider volume = _root.Q<Slider>("master-volume-slider");
        if (volume != null)
        {
            volume.SetValueWithoutNotify(PlayerPrefs.GetFloat(VolumeKey, 1f));
            AudioListener.volume = volume.value;
            volume.RegisterValueChangedCallback(change => {
                AudioListener.volume = change.newValue;
                PlayerPrefs.SetFloat(VolumeKey, change.newValue);
            });
        }

        DropdownField quality = _root.Q<DropdownField>("quality-dropdown");
        if (quality != null)
        {
            quality.choices = new List<string>(QualitySettings.names);
            quality.index = QualitySettings.GetQualityLevel();
            quality.RegisterValueChangedCallback(_ => QualitySettings.SetQualityLevel(quality.index));
        }

        Toggle fullscreen = _root.Q<Toggle>("fullscreen-toggle");
        if (fullscreen != null)
        {
            fullscreen.SetValueWithoutNotify(Screen.fullScreen);
            fullscreen.RegisterValueChangedCallback(change => Screen.fullScreen = change.newValue);
        }
    }

    // ---------- Screen navigation ----------

    /// <summary>Opens a screen and remembers the current one so Back can return to it.</summary>
    private void Open(string screenName)
    {
        if (_current != null) _history.Push(_current);
        Display(screenName);
    }

    private void Back()
    {
        if (_history.Count > 0) Display(_history.Pop());
    }

    private void Display(string screenName)
    {
        foreach (KeyValuePair<string, VisualElement> pair in _screens)
            pair.Value.EnableInClassList("hidden", pair.Key != screenName);

        _root.style.display = DisplayStyle.Flex;
        _current = screenName;
    }

    private void CloseAll()
    {
        foreach (VisualElement screen in _screens.Values)
            screen.AddToClassList("hidden");

        _root.style.display = DisplayStyle.None;
        _current = null;
        _history.Clear();
    }

    // ---------- Pause and death ----------

    private void Pause()
    {
        _isPaused = true;
        _history.Clear();
        Display("pause-menu");
        UiMode.Set(true);
    }

    private void ResumeGame()
    {
        _isPaused = false;
        CloseAll();
        UiMode.Set(false);
    }

    private void ShowDeathMenu()
    {
        _isDead = true;
        _history.Clear();
        Display("death-menu");
        UiMode.Set(true);
    }

    // ---------- Scene management ----------

    private void StartNewGame()
    {
        // TODO when the save system exists: SaveSystem.Delete();
        LoadScene(_mainLevelScene);
    }

    private void Continue()
    {
        // GameManager.Start applies the save when the level loads.
        LoadScene(_mainLevelScene);
    }

    private void RestartGame() => LoadScene(SceneManager.GetActiveScene().name);

    private void ReturnToMainMenu() => LoadScene(_mainMenuScene);

    private static void LoadScene(string sceneName)
    {
        Time.timeScale = 1f; // easy to forget, and it carries over between scenes
        SceneManager.LoadScene(sceneName);
    }

    private void QuitGame()
    {
        Time.timeScale = 1f;
        Application.Quit();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    // TODO when the save system exists: return SaveSystem.HasSave;
    private static bool HasSave() => false;

    private static bool PausePressed() =>
        (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame) ||
        (Gamepad.current != null && Gamepad.current.startButton.wasPressedThisFrame);
}