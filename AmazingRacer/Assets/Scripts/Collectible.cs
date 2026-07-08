using UnityEngine;

// 挂载到所有需要被收集的3D物体上（比如你场景里的Animal）
public class Collectible : MonoBehaviour
{
    [Header("收集触发条件")]
    public string targetTag = "Player"; // 只被带这个Tag的物体收集

    [Header("收集效果（可选）")]
    public bool destroyOnCollect = true; // 收集后是否销毁自己
    public float destroyDelay = 0f;      // 延迟销毁（比如播放完特效再消失）

    private void OnTriggerEnter(Collider other)
    {
        // 只有当碰到的物体Tag和目标Tag一致时，才触发收集
        if (other.CompareTag(targetTag))
        {
            Collect(other.gameObject);
        }
    }

    /// <summary>
    /// 收集逻辑
    /// </summary>
    /// <param name="collector">收集者（玩家）</param>
    public virtual void Collect(GameObject collector)
    {
        Debug.Log($"收集了：{gameObject.name}");

        // 收集后销毁自己
        if (destroyOnCollect)
        {
            Destroy(gameObject, destroyDelay);
        }
    }
}