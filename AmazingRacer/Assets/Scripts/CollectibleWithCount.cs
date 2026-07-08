using UnityEngine;

// 这个脚本是子类，用来实现计数逻辑，挂载到你的收集物上
public class CollectibleWithCount : Collectible
{
    // 重写基类的Collect方法
    public override void Collect(GameObject collector)
    {
        // 调用基类的逻辑（销毁、日志）
        base.Collect(collector);

        // 额外添加计数逻辑
        CollectManager3D manager = FindObjectOfType<CollectManager3D>();
        if (manager != null)
        {
            manager.AddCollect();
        }
    }
}