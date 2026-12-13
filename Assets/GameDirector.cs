using UnityEngine;
using TMPro;

/// <summary>
/// 導演 (Director)：
/// - 更新 UI（金錢 Money、倒數時間 Timer）
/// - 接收角色通知，更新分數
/// - 時間結束後停止遊戲
/// </summary>
public class GameDirector : MonoBehaviour
{
    public static GameDirector Instance { get; private set; }

    [Header("UI (TextMeshPro)")]
    public TMP_Text moneyText;
    public TMP_Text timerText;
    public GameObject gameOverPanel;   // 可選：結束時顯示的面板
    public TMP_Text finalScoreText;    // 可選：結束面板上的最終金額

    [Header("遊戲設定")]
    public float gameTime = 60f;       // 倒數秒數

    public int Money { get; private set; }
    public bool IsPlaying { get; private set; }

    float timeLeft;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Money = 0;
        timeLeft = gameTime;
        IsPlaying = true;
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        UpdateUI();
    }

    void Update()
    {
        if (!IsPlaying) return;

        timeLeft -= Time.deltaTime;
        if (timeLeft <= 0f)
        {
            timeLeft = 0f;
            EndGame();
        }
        UpdateUI();
    }

    // 角色接到東西時呼叫
    public void AddMoney(int amount)
    {
        if (!IsPlaying) return;
        Money += amount;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (moneyText != null) moneyText.text = "Money: " + Money;
        if (timerText != null) timerText.text = "Time: " + Mathf.CeilToInt(timeLeft);
    }

    void EndGame()
    {
        IsPlaying = false;
        Debug.Log("遊戲結束！最終金額：" + Money);

        if (moneyText != null) moneyText.gameObject.SetActive(false);
        if (timerText != null) timerText.gameObject.SetActive(false);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        if (finalScoreText != null) finalScoreText.text = "Final: " + Money;
    }
}