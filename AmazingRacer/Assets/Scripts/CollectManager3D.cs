using UnityEngine;
using UnityEngine.UI;

public class CollectManager3D : MonoBehaviour
{
    [Header("收集计数UI（可选）")]
    public Text collectCountText;
    public int totalCollectibles; // 场景里总共有多少个可收集物

    private int collectedCount = 0;

    void Start()
    {
        // 自动统计场景中所有带Collectible脚本的物体数量
        totalCollectibles = FindObjectsOfType<Collectible>().Length;
        UpdateUI();
    }

    // 给道具调用，增加计数
    public void AddCollect()
    {
        collectedCount++;
        UpdateUI();

        if (collectedCount >= totalCollectibles)
        {
            Debug.Log("所有道具收集完毕！");
        }
    }

    void UpdateUI()
    {
        if (collectCountText != null)
        {
            collectCountText.text = $"收集：{collectedCount}/{totalCollectibles}";
        }
    }
}