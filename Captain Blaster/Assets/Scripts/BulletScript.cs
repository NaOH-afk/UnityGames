using UnityEngine;
using System.Collections;

public class BulletScript : MonoBehaviour
{
    float speed = 20f;
    GameControlScript control;

    // 爆炸粒子（你在Inspector拖小爆炸）
    public GameObject hitExplosion;

    void Start()
    {
        control = GameObject.Find("GameControl").GetComponent<GameControlScript>();
    }

    void Update()
    {
        transform.Translate(Vector3.up * speed * Time.deltaTime);
    }

    void OnCollisionEnter(Collision other)
    {
        // 生成爆炸
        if (hitExplosion != null)
        {
            Instantiate(hitExplosion, transform.position, Quaternion.identity);
        }

        Destroy(other.gameObject);
        control.AddScore();
        Destroy(this.gameObject);
    }
}