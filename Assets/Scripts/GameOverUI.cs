// using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameOverUI : MonoBehaviour
{
    [SerializeField] private GameObject gameOverUI; // 結算畫面
    [SerializeField] private TextMeshProUGUI finalScoreText; // 最終分數
    [SerializeField] private Button restartButton; // 重新開始按鈕
    [SerializeField] private Button returnButton; // 返回標題畫面按鈕
    // TODO：之後再接線上排行榜
    // [SerializeField] private TextMeshProUGUI leaderboardText; // 顯示本機排行榜前五名
    // [SerializeField] private InputField playerNameInput; // 供玩家輸入或修改名稱
    // private const string NameKey = "Christmas.Name"; // PlayerPrefs 儲存玩家名稱用的鍵值
    // private Leaderboard board; // 包含本局成績的本機排行榜
    // private int rank; // 本局在排行榜中的索引，從 0 開始，未上榜為 -1

    private void Awake()
    {
        gameOverUI.SetActive(false);
    }

    void Start()
    {
        GameManager.OnGameOver += ShowResults;

        restartButton.onClick.AddListener(RestartGame);
        returnButton.onClick.AddListener(ReturnToTitle);

        // if (playerNameInput) playerNameInput.onEndEdit.AddListener(SaveName);
    }

    void OnDestroy()
    {
        GameManager.OnGameOver -= ShowResults;

        // if (playerNameInput) playerNameInput.onEndEdit.RemoveListener(SaveName);
    }

    /// <summary>
    /// 顯示遊戲結算畫面，並更新分數與排行榜
    /// </summary>
    /// <param name="score"></param>
    private void ShowResults()
    {
        // // 沿用上次儲存的名字，首次遊玩預設為 Guest
        // string player = PlayerPrefs.GetString(NameKey, "Guest"); 
        // board = Leaderboard.Load();
        // rank = board.Record(player, score);
        // if (playerNameInput) playerNameInput.SetTextWithoutNotify(player);
        
        finalScoreText.SetText("{0}", GameManager.Instance.CurrentScore());
        // UpdateLeaderboard();
        gameOverUI.SetActive(true);
    }

    // private void SaveName(string value)
    // {
    //     if (board == null) return;
    //     string player = string.IsNullOrWhiteSpace(value) ? "Guest" : value.Trim(); // 移除名字前後的空白，留空時使用 Guest
    //     playerNameInput.SetTextWithoutNotify(player);
    //     PlayerPrefs.SetString(NameKey, player);

    //     // 只修改本局的紀錄，未上榜時只記住名字。
    //     if (rank >= 0) board.Rename(rank, player);
    //     else PlayerPrefs.Save();
    //     UpdateLeaderboard();
    // }

    // private void UpdateLeaderboard()
    // {
    //     if (!leaderboardText) return;
    //     var text = new StringBuilder(); // 逐行組合排行榜文字
    //     for (int i = 0; i < board.Entries.Count; i++)
    //     {
    //         var entry = board.Entries[i]; // 目前名次對應的玩家名稱與分數
    //         text.AppendLine($"{i + 1}.  {entry.name}   {entry.score}");
    //     }
    //     leaderboardText.supportRichText = false;
    //     leaderboardText.text = text.ToString();
    // }

    /// <summary>
    /// 重新開始遊戲，載入遊戲場景
    /// </summary>
    private void RestartGame() => SceneManager.LoadScene("GameScene");

    /// <summary>
    /// 返回標題畫面，載入標題場景
    /// </summary>
    private void ReturnToTitle() => SceneManager.LoadScene("TitleScene");
}
