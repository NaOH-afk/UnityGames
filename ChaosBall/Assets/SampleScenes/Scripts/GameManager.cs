using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public Text timerText;
    public Button restartButton;

    private float gameTime;
    private bool isPlaying = true;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        // 开始时隐藏按钮
        restartButton.gameObject.SetActive(false);
        gameTime = 0;
    }

    void Update()
    {
        if (isPlaying)
        {
            gameTime += Time.deltaTime;
            // 格式化时间：分:秒.毫秒
            timerText.text = string.Format("{0:00}:{1:00}.{2:00}",
                Mathf.FloorToInt(gameTime / 60),
                Mathf.FloorToInt(gameTime % 60),
                Mathf.FloorToInt((gameTime * 100) % 100));
        }
    }

    // 游戏胜利/完成时调用
    public void GameFinish()
    {
        isPlaying = false;
        restartButton.gameObject.SetActive(true);
    }

    // 按钮点击：重新开始
    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}