using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    public GameControlScript control; // 改成 public，方便拖曳赋值
    public GameObject obstacle;
    public GameObject powerup;    // 道具1
    public GameObject powerup1;   // 道具2

    float timeElapsed = 0;
    float spawnCycle = 0.5f;
    bool spawnPowerup = true;

    void Start()
    {
        // 如果你坚持用自动获取，确保此物体上有 GameControlScript
        if (control == null)
            control = GetComponent<GameControlScript>();
    }

    void Update()
    {
        timeElapsed += Time.deltaTime;

        if (timeElapsed > spawnCycle)
        {
            if (spawnPowerup)
            {
                // ======================
                // 随机生成 道具1 或 道具2
                // ======================
                GameObject temp;
                if (Random.value > 0.5f)
                    temp = Instantiate(powerup);
                else
                    temp = Instantiate(powerup1);

                // 赋值控制脚本
                temp.GetComponent<PowerupScript>().control = control;

                // 随机位置
                Vector3 pos = temp.transform.position;
                temp.transform.position = new Vector3(Random.Range(-3, 4), pos.y, pos.z);
            }
            else
            {
                // 生成障碍物
                GameObject temp = Instantiate(obstacle);
                temp.GetComponent<ObstacleScript>().control = control;

                Vector3 pos = temp.transform.position;
                temp.transform.position = new Vector3(Random.Range(-3, 4), pos.y, pos.z);
            }

            timeElapsed -= spawnCycle;
            spawnPowerup = !spawnPowerup; // 切换生成类型
        }
    }
}