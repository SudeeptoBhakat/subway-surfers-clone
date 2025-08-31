using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.EventSystems;
public class GameSessionManager : MonoBehaviour
{
    public static GameSessionManager Instance;

    [Header("UI")]
    public Text coinText;
    public Text scoreText;
    public Text highScoreText;
    public Text totalCoinText;
    public Text MainMenutotalCoinText;
    public Text MainMenuHighScoreText;

    public GameObject settingsPanel;


    public GameObject GameOverPanel;

    [Header("Game Session Settings")]
    private int currentCoin = 0;
    private int totalCoin = 0;
    public float scorePerSecond = 10f;
    private int currentScore;
    private float scoreTimer = 0f;
    public int highScore = 0;
    private bool isScoring = false;
    private bool isGameOver = false;
    [Header("Game Start")]
    public GameObject MainMenuCanvas;
    public GameObject GameUI;
    public bool gamestarted = false;
    public RunnerPlayerController[] playerControllers;

    [SerializeField] private float startSpeed = 8f;
    [SerializeField] private float maxSpeed = 20f;
    [SerializeField] private float speedIncreaseRate = 0.1f;
    private float currentSpeed;


    [Header("Pause UI")]
    public GameObject PauseMenuPanel;

    [Header("Audio Settings")]
    public AudioSource bgMusicSource;
    public AudioClip bgMusicClip;
    public AudioSource sfxSource;
    public AudioClip coinSound;
    public AudioClip gameOverSound;

    [Header("Volume Control")]
    public Slider musicVolumeSlider;

    void Awake()
    {
        Instance = this;
    }

    public void Start()
    {
        float savedBGVolume = PlayerPrefs.GetFloat("BGVolume", 1f);
        float savedSFXVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);

        musicVolumeSlider.value = savedBGVolume;
        savedBGVolume = musicVolumeSlider.value;

        bgMusicSource.clip = bgMusicClip;
        bgMusicSource.loop = true;
        bgMusicSource.volume = savedBGVolume;
        bgMusicSource.Play();
        sfxSource.volume = savedSFXVolume;

        musicVolumeSlider.onValueChanged.AddListener(SetBGVolume);

        totalCoin = PlayerPrefs.GetInt("TotalCoins", 0);
        highScore = PlayerPrefs.GetInt("HighScore", 0);
        currentCoin = 0;
        currentScore = 0;
        scoreTimer = 0f;
        isGameOver = false;
        isScoring = false;

        for (int i = 0; i < playerControllers.Length; i++)
        {
            playerControllers[i].forwardSpeed = 0f;
        }
        foreach (var controller in playerControllers)
        {
            if (controller != null)
            {
                controller.forwardSpeed = 0f;
            }
        }
        MainMenuCanvas.SetActive(true);
        GameUI.SetActive(false);

        UpdateUI();
    }

    void Update()
    {
        if (!gamestarted)
        {
#if UNITY_EDITOR || UNITY_STANDALONE
            // Space OR Mouse click
            if ((Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
                && !EventSystem.current.IsPointerOverGameObject())
            {
                StartGame();
            }
#elif UNITY_IOS || UNITY_ANDROID
        if (Input.touchCount > 0 && 
            Input.GetTouch(0).phase == TouchPhase.Began &&
            !EventSystem.current.IsPointerOverGameObject(Input.GetTouch(0).fingerId))
        {
            StartGame();
        }
#endif
        }
        if (gamestarted)
        {
            if (currentSpeed < maxSpeed)
            {
                currentSpeed += speedIncreaseRate * Time.deltaTime;
                for (int i = 0; i < playerControllers.Length; i++)
                {
                    playerControllers[i].forwardSpeed = currentSpeed;
                }
            }
        }

        if (isScoring && !isGameOver)
        {
            scoreTimer += Time.deltaTime;
            float interval = 1f / scorePerSecond;
            while (scoreTimer >= interval)
            {
                currentScore += 1;
                scoreTimer -= interval;
                if (currentScore > highScore)
                {
                    highScore = currentScore;
                    PlayerPrefs.SetInt("HighScore", highScore);
                }
            }
            UpdateUI();
        }
    }


    private void StartGame()
    {
        gamestarted = true;
        isScoring = true;
        currentSpeed = startSpeed;

        for (int i = 0; i < playerControllers.Length; i++)
        {
            playerControllers[i].forwardSpeed = currentSpeed;
        }

        MainMenuCanvas.SetActive(false);
        GameUI.SetActive(true);
    }

    public void AddCoin(int amount)
    {
        if (coinSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(coinSound);
        }

        currentCoin += amount;
        totalCoin += amount;

        PlayerPrefs.SetInt("LastRunCoins", currentCoin);
        PlayerPrefs.SetInt("TotalCoins", totalCoin);

        UpdateUI();
    }

    public void TriggerGameOver()
    {
        if (isGameOver) return;
        if (bgMusicSource != null)
        {
            bgMusicSource.Stop();
        }
        if (gameOverSound != null && sfxSource != null)
        {
            sfxSource.PlayOneShot(gameOverSound);
        }
        isGameOver = true;
        isScoring = false;
        if (currentScore > highScore)
        {
            highScore = currentScore;
            PlayerPrefs.SetInt("HighScore", highScore);
        }
        GameOverPanel.SetActive(true);

        foreach (RunnerPlayerController controller in playerControllers)
        {
            controller.forwardSpeed = 0f;
        }
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        Time.timeScale = 0f;
        isScoring = false;
        PauseMenuPanel.SetActive(true);
    }

    public void ResumeGame()
    {
        PauseMenuPanel.SetActive(false);
        Time.timeScale = 1f;
        isScoring = true;
    }

    public void UpdateUI()
    {
        coinText.text = currentCoin.ToString();
        scoreText.text = currentScore.ToString();
        highScoreText.text = highScore.ToString();
        totalCoinText.text = totalCoin.ToString();
        MainMenutotalCoinText.text = totalCoin.ToString();
        MainMenuHighScoreText.text = highScore.ToString();
    }

    public void OpenSettings()
    {
        gamestarted = false;
        settingsPanel.SetActive(true);
        MainMenuCanvas.SetActive(false);

    }
    public void CloseSettings()
    {
        settingsPanel.SetActive(false);
        MainMenuCanvas.SetActive(true);
    }

    public void SetBGVolume(float volume)
    {
        bgMusicSource.volume = volume;
        sfxSource.volume = volume;
        PlayerPrefs.SetFloat("BGVolume", volume);

    }

}

