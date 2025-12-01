using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;

    [Header("Start Panel")]
    [SerializeField]
    private GameObject startPanel;

    [SerializeField]
    private TMP_InputField nameText;

    [SerializeField]
    private Button startButton;

    [SerializeField]
    private Button exitButton;

    [Header("Retry Panel")]
    [SerializeField]
    private GameObject retryPanel;

    [SerializeField]
    private Button retryButton;

    [SerializeField]
    private Button mainMenuButton;

    [Header("Play Mode Panel")]
    [SerializeField]
    private GameObject playModePanel;

    [SerializeField]
    private GameObject pausePanel;

    [SerializeField]
    private Button pauseButton;

    [SerializeField]
    private Button resumeButton;

    [SerializeField]
    private Button mainMenu2Button;

    [Header("Game Stats UI")]
    [SerializeField]
    private TextMeshProUGUI timerText;

    [SerializeField]
    private TextMeshProUGUI scoreText;

    [SerializeField]
    private GameObject gameOverPanel;

    private bool isPaused = false;
    public bool IsPaused
    {
        get { return isPaused; }
    }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(this.gameObject);
    }

    private void OnEnable()
    {
        ChangeGameState(GameState.Menu);

        // Initialize start button interactable based on name field
        startButton.onClick.AddListener(OnStartGame);
        retryButton.onClick.AddListener(OnRetryGame);
        exitButton.onClick.AddListener(OnExitGame);
        mainMenuButton.onClick.AddListener(OnMainMenu);
        pauseButton.onClick.AddListener(OnPauseGame);
        resumeButton.onClick.AddListener(OnResumeGame);
        mainMenu2Button.onClick.AddListener(OnMainMenu);

        // Wire up name input validation so the Start button is only enabled when a name is entered
        if (nameText != null)
        {
            nameText.onValueChanged.AddListener(UpdateStartButtonState);
            startButton.interactable = !string.IsNullOrWhiteSpace(nameText.text);
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && playModePanel.activeInHierarchy == true)
            OnPauseGame();
    }

    private void OnStartGame()
    {
        if (nameText == null || string.IsNullOrWhiteSpace(nameText.text))
        {
            Debug.LogWarning("Please enter a name before starting the game.");
            if (nameText != null)
                nameText.ActivateInputField();
            return;
        }

        GameManager.Instance.StartGame();
        ChangeGameState(GameState.Game);
    }

    private void OnRetryGame()
    {
        // Restart the game and switch to play state
        if (GameManager.Instance != null)
        {
            GameManager.Instance.StartGame();
        }

        ChangeGameState(GameState.Game);
        isPaused = false;
        if (pausePanel != null)
            pausePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnExitGame()
    {
        Application.Quit();
    }

    private void OnMainMenu()
    {
        ChangeGameState(GameState.Menu);
        isPaused = false;
        pausePanel.SetActive(false);
    }

    private void OnPauseGame()
    {
        if (!GameManager.Instance.IsGameActive)
            return;

        isPaused = true;
        pausePanel.SetActive(true);

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    private void OnResumeGame()
    {
        isPaused = false;
        pausePanel.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void ChangeGameState(GameState gameState)
    {
        startPanel.SetActive(gameState == GameState.Menu);
        playModePanel.SetActive(gameState == GameState.Game);
        retryPanel.SetActive(gameState == GameState.GameOver);
    }

    public void UpdateTimer(float timeRemaining)
    {
        if (isPaused)
            return;
        timerText.text = "Time Remaining \n" + Mathf.CeilToInt(timeRemaining) + "s";
    }

    public void UpdateScore(int score)
    {
        scoreText.text = "Score \n" + score;
    }

    public void ToggleGameOverPanel(bool state)
    {
        gameOverPanel.SetActive(state);
    }

    private void OnDisable()
    {
        startButton.onClick.RemoveListener(OnStartGame);
        if (nameText != null)
            nameText.onValueChanged.RemoveListener(UpdateStartButtonState);
        retryButton.onClick.RemoveListener(OnRetryGame);
        exitButton.onClick.RemoveListener(OnExitGame);
        mainMenuButton.onClick.RemoveListener(OnMainMenu);
        pauseButton.onClick.RemoveListener(OnPauseGame);
        resumeButton.onClick.RemoveListener(OnResumeGame);
        mainMenu2Button.onClick.RemoveListener(OnMainMenu);
    }

    private void UpdateStartButtonState(string newText)
    {
        if (startButton != null)
            startButton.interactable = !string.IsNullOrWhiteSpace(newText);
    }
}
