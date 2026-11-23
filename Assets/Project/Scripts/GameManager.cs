using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public enum GameState { Playing, Paused, Failed, Won }

    [SerializeField] private PlayerHealth _playerHealth;
    [SerializeField] private GameObject _failScreen;

    public GameState State { get; private set; } = GameState.Playing;

    private void OnEnable() => _playerHealth.Died += OnPlayerDied;
    private void OnDisable() => _playerHealth.Died -= OnPlayerDied;

    private void OnPlayerDied() {
        if (State != GameState.Playing) return;

        State = GameState.Failed;
        _failScreen.SetActive(true);
        Time.timeScale = 0f; // optional: freeze the world
    }

    public void Restart() {
        Time.timeScale = 1f; // easy to forget, and it carries over between scenes
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}