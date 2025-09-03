using UnityEngine;
using TMPro;

public class GameUIManager : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public GameObject gameoverUI;

    private static GameUIManager instance;

    void Awake()
    {
        instance = this;

        if (gameoverUI != null)
            gameoverUI.SetActive(false); // 게임 오버 UI는 시작 시 꺼둠
    }

    public static void UpdateScore(int score)
    {
        if (instance != null && instance.scoreText != null)
        {
            instance.scoreText.text = "Score: " + score;
        }
    }

    public static void ShowGameOver()
    {
        if (instance != null && instance.gameoverUI != null)
        {
            instance.gameoverUI.SetActive(true);
        }
    }
}
