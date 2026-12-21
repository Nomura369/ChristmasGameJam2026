using System;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    // 整個遊戲的控制管理
    public static GameManager Instance { get; private set; } // Singleton
    public static event Action OnGameOver; // 遊戲結束事件（參數：分數）
    
    private string currentSceneName;

    [Header("主遊戲 - 控制參數")]
    [SerializeField] private float gameDuration = 12.0f; // 遊玩時間（秒）
    [SerializeField] private float baseScrollSpeed = 6.5f;   // 起始捲動速度
    [SerializeField] private float maxSpeedMultiplier = 1.0f; // 最高捲動速度倍率

    // 遊戲主體 - 即時狀態
    private float timeRemaining; // 剩餘遊玩時間（秒）
    private int currentScore; // 當前分數
    private float currentSpeedMultiplier; // 當前捲動速度倍率
    private bool isGameActive; // 遊戲是否正在進行中
    public int CurrentScore() => currentScore;
    public bool IsGameActive() => isGameActive;
    public float CurrentScrollSpeed() => baseScrollSpeed * currentSpeedMultiplier;

    [Header("主遊戲 - UI 參照")]
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI scoreText;
    // TODO：改用事件處理 Game Over 畫面
    // public GameObject gameOverPanel;
    // public Text finalScoreText;
    // public Text leaderboardText;

    void Awake() // 僅觸發一次
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);

        DontDestroyOnLoad(gameObject); // 跨場景不會重新載入
    }

    void Start() // 僅觸發一次
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        StartButton.OnEnterGame += EnterGameScene;
        TutorialUI.OnTutorialComplete += StartGame;

        isGameActive = false;
    }

    void Update()
    {
        if(currentSceneName != "GameScene" || !isGameActive) return;

        // 遊戲時間倒數
        timeRemaining -= Time.deltaTime;

        // 計算目前速度倍率（平滑線性加速；1.0x -> maxSpeedMultiplier)
        float progress = Mathf.Clamp01(1f - (timeRemaining / gameDuration));
        currentSpeedMultiplier = Mathf.Lerp(1.0f, maxSpeedMultiplier, progress);

        if (timeRemaining <= 0f)
        {
            timeRemaining = 0f;
            EndGame();
        }

        UpdateStatusUI();
    }

    void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        StartButton.OnEnterGame -= EnterGameScene;
        TutorialUI.OnTutorialComplete -= StartGame;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode) // 每次場景載入時觸發
    {
        currentSceneName = scene.name;
    }

    /// <summary>
    /// 進入遊戲主場景
    /// </summary>
    private void EnterGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    /// <summary>
    /// 遊戲開始，初始化遊戲狀態
    /// </summary>
    private void StartGame()
    {
        if (isGameActive) return;

        isGameActive = true;
        timeRemaining = gameDuration;
        currentScore = 0;
        currentSpeedMultiplier = 1.0f;
        timerText = GameObject.Find("TimerText").GetComponent<TextMeshProUGUI>();
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();

        UpdateStatusUI();

        // TODO：是否需要加倒數動畫
    }

    /// <summary>
    /// 禮物投擲失敗，觸發鏡頭震動
    /// </summary>
    // public void TriggerMissFeedback()
    // {
    //     if (CameraShake.Instance != null)
    //     {
    //         CameraShake.Instance.Shake(0.2f, 0.25f);
    //     }
    // }

    /// <summary>
    /// 更新遊戲畫面 UI 顯示
    /// </summary>
    private void UpdateStatusUI()
    {
        timerText.text = $"{timeRemaining:F1}s"; // 小數點後 1 位
        scoreText.SetText("Scores: {0}", currentScore);
    }

    /// <summary>
    /// 遊戲結束的後續處理
    /// </summary>
    private void EndGame()
    {
        isGameActive = false;
        OnGameOver?.Invoke();
    }

    /// <summary>
    /// 根據禮物是否成功投進正確的煙囪，決定是否加分
    /// </summary>
    /// <param name="points"></param>
    public void AddScore(int points = 1)
    {
        if (!isGameActive) return;
        currentScore += points;
        UpdateStatusUI();
    }
}
