using UnityEngine;

public class MeteorSpawnScript : MonoBehaviour
{
    [Header("基础生成设置")]
    float spawnThreshold = 200;
    float spawnDecrement = 0.1f;

    [Header("两种流星预制体")]
    public GameObject meteorType1;  // 流星1（原来的）
    public GameObject meteorType2;  // 流星2（新增的）

    void Update()
    {
        if (Random.Range(0, spawnThreshold) <= 1)
        {
            Vector3 pos = transform.position;
            Vector3 spawnPos = new Vector3(pos.x + Random.Range(-6, 6), pos.y, pos.z);

            // ====================== 核心：随机选一种流星生成 ======================
            GameObject selectedMeteor = Random.value > 0.5f ? meteorType1 : meteorType2;

            // 生成选中的流星
            if (selectedMeteor != null)
            {
                Instantiate(selectedMeteor, spawnPos, Quaternion.identity);
            }
            // ====================================================================

            // 难度递增
            spawnThreshold -= spawnDecrement;
            if (spawnThreshold < 2) spawnThreshold = 2;
        }
    }
}