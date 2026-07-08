using UnityEngine;

public class HeightRespawn : MonoBehaviour
{
    [Header("复活设置")]
    public Transform spawnPoint;
    public float deathHeight = -10f;
    public float respawnCooldown = 2f;
    public float safeHeightOffset = 2f;

    private CharacterController cc;
    private float lastRespawnTime;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Time.time < lastRespawnTime + respawnCooldown)
            return;

        if (transform.position.y < deathHeight)
        {
            RespawnPlayer();
        }
    }

    void RespawnPlayer()
    {
        // 1. 禁用CharacterController
        cc.enabled = false;

        // 2. 传送到安全的出生点
        Vector3 safeSpawnPos = spawnPoint.position + Vector3.up * safeHeightOffset;
        transform.position = safeSpawnPos;
        transform.rotation = spawnPoint.rotation;

        // 3. 重新启用CharacterController
        cc.enabled = true;

        // 4. 重置速度
        if (TryGetComponent(out Rigidbody rb))
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        // 通知GameControl保持游戏运行
        GameControlScript gameControl = FindObjectOfType<GameControlScript>();
        if (gameControl != null)
        {
            gameControl.OnPlayerRespawn();
        }

        // 复活后锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        lastRespawnTime = Time.time;
        Debug.Log("玩家复活，游戏继续运行");
    }
}