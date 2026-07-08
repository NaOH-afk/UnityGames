using UnityEngine;

public class WaterRespawn : MonoBehaviour
{
    // 拖入你的出生点物体
    public Transform spawnPoint;
    // 拖入你的玩家角色
    public GameObject player;

    // 确保水的碰撞体勾选了Is Trigger
    private void OnTriggerEnter(Collider other)
    {
        // 检测碰撞的是不是玩家
        if (other.CompareTag("Player"))
        {
            RespawnPlayer();
        }
    }

    void RespawnPlayer()
    {
        // 把玩家传送到出生点
        player.transform.position = spawnPoint.position;
        // 重置玩家速度（防止惯性导致再次掉下去）
        if (player.TryGetComponent(out Rigidbody rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        // 如果是CharacterController，重置移动
        if (player.TryGetComponent(out CharacterController cc))
        {
            cc.enabled = false;
            cc.enabled = true;
        }
        Debug.Log("玩家掉进水坑，复活成功！");
    }
}