using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState { Menu, Playing, Paused, GameOver }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public static event Action OnGameStart;    // <-- event enemies can subscribe to
    public static event Action OnGameOver;     // optional

    [Header("Scene references")]
    public GameObject playerRoot;         // scene instance of Player (drag from hierarchy)
    public GameObject mainMenuCanvas;
    public GameObject pauseCanvas;
    public GameObject gameOverCanvas;
    public GameObject playerUICanvas;
    public Camera menuCamera;

    public GameState State { get; private set; } = GameState.Menu;

    private void Awake()
    {
        if (Instance != null && Instance != this) Destroy(gameObject);
        else Instance = this;

        if (Camera.main == null)
            Debug.LogWarning("GameManager: No Main Camera found. UI Canvases using Screen Space - Camera may not render correctly.");

        if (UnityEngine.Object.FindFirstObjectByType<UnityEngine.EventSystems.EventSystem>() == null)
            Debug.LogWarning("GameManager: No EventSystem found in scene. UI input won't work without an EventSystem.");

        if (playerRoot != null) playerRoot.SetActive(false);
        SetCanvas(mainMenuCanvas, false);
        SetCanvas(pauseCanvas, false);
        SetCanvas(gameOverCanvas, false);
        SetCanvas(playerUICanvas, false);

        Time.timeScale = 0f;
    }

    private void Start()
    {
        EnterMenu();
    }

    public void EnterMenu()
    {
        State = GameState.Menu;
        if (playerRoot != null) playerRoot.SetActive(false);
        if (menuCamera != null)
        {
            menuCamera.gameObject.SetActive(true);
            Camera camComponent = menuCamera.GetComponent<Camera>();
            AudioListener listener = menuCamera.GetComponent<AudioListener>();
            if (camComponent != null) camComponent.enabled = true;
            if (listener != null) listener.enabled = true;
        }
        SetCanvas(mainMenuCanvas, true);
        SetCanvas(pauseCanvas, false);
        SetCanvas(gameOverCanvas, false);
        SetCanvas(playerUICanvas, false);
        Time.timeScale = 0f;
    }

    public void StartGame()
    {
        if (ScoreManager.Instance != null)
            ScoreManager.Instance.ResetScore();
            
        State = GameState.Playing;
        if (menuCamera != null)
        {
            Debug.Log("Disabling menu camera");
            Camera camComponent = menuCamera.GetComponent<Camera>();
            AudioListener audioListener = menuCamera.GetComponent<AudioListener>();

            if (camComponent != null) camComponent.enabled = false;
            if (audioListener != null) audioListener.enabled = false;

            menuCamera.gameObject.SetActive(false);
        } 
        
        if (playerRoot != null) playerRoot.SetActive(true);

        // make sure UI toggles are correct
        SetCanvas(mainMenuCanvas, false);
        SetCanvas(pauseCanvas, false);
        SetCanvas(gameOverCanvas, false);
        SetCanvas(playerUICanvas, true);

        // resume time
        Time.timeScale = 1f;

        // Notify listeners (enemies, spawners, etc.) that the actual game started
        OnGameStart?.Invoke();
    }

    public void TogglePause()
    {
        if (State == GameState.Menu || State == GameState.GameOver) return;

        if (State == GameState.Playing)
            PauseGame();
        else if (State == GameState.Paused)
            ResumeGame();
    }

    public void PauseGame()
    {
        State = GameState.Paused;
        Time.timeScale = 0f;
        SetCanvas(pauseCanvas, true);
        SetCanvas(playerUICanvas, false);
    }

    public void ResumeGame()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
        SetCanvas(pauseCanvas, false);
        SetCanvas(playerUICanvas, true);
    }

    public void EndGame()
    {
        State = GameState.GameOver;
        Time.timeScale = 0f;
        SetCanvas(gameOverCanvas, true);
        SetCanvas(playerUICanvas, false);

        OnGameOver?.Invoke();
    }

    public void BackToMenu()
    {
        Time.timeScale = 1f; // reset
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    private void SetCanvas(GameObject go, bool show)
    {
        if (go == null)
        {
            Debug.LogWarning($"GameManager: Attempted to set canvas active={show} but reference is null. Please assign it in the inspector.");
            return;
        }
        go.SetActive(show);
    }
}
