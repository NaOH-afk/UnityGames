using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class PlayerScript : MonoBehaviour
{
    [Header("移动设置")]
    public float speed = 10f;
    public float limitX = 7f;
    public float limitY = 4f;

    [Header("子弹设置")]
    public GameObject bullet;
    public float bulletThreshold = 0.01f;
    public float angle = 12f;
    float elapsedTime = 0;

    [Header("生命设置")]
    public int maxLives = 3;
    private int currentLives;
    public float invincibleTime = 0.5f;
    private bool isInvincible = false;

    public GameControlScript control;
    Renderer playerRenderer;

    [Header("UI设置")]
    public Text livesText;

    // 玩家爆炸粒子（拖大爆炸）
    public GameObject playerExplosion;

    void Start()
    {
        currentLives = maxLives;
        playerRenderer = GetComponent<Renderer>();
        UpdateLivesUI();
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;

        float moveX = 0;
        float moveY = 0;

        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) moveX = -1;
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) moveX = 1;
        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) moveY = 1;
        if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) moveY = -1;

        transform.Translate(moveX * speed * Time.deltaTime, moveY * speed * Time.deltaTime, 0, Space.World);

        transform.position = new Vector3(
            Mathf.Clamp(transform.position.x, -limitX, limitX),
            Mathf.Clamp(transform.position.y, -limitY, limitY),
            -5f
        );

        if (Input.GetButtonDown("Jump") && elapsedTime > bulletThreshold)
        {
            int bulletCount = 3;
            for (int i = 0; i < bulletCount; i++)
            {
                float bulletAngle = 0;
                if (i == 0) bulletAngle = angle;
                if (i == 2) bulletAngle = -angle;

                Quaternion rot = Quaternion.Euler(0, 0, bulletAngle);
                float offsetX = (i - 1) * 0.15f;
                Vector3 bulletPos = new Vector3(transform.position.x + offsetX, transform.position.y + 1.2f, -5f);
                Instantiate(bullet, bulletPos, rot);
            }
            elapsedTime = 0f;
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (isInvincible) return;

        TakeDamage();
        Destroy(other.gameObject);
    }

    void TakeDamage()
    {
        currentLives--;
        UpdateLivesUI();

        // 受伤时生成爆炸
        if (playerExplosion != null)
        {
            Instantiate(playerExplosion, transform.position, Quaternion.identity);
        }

        if (currentLives <= 0)
        {
            control.PlayerDied();
            Destroy(gameObject);
        }
        else
        {
            StartCoroutine(InvincibleCoroutine());
        }
    }

    IEnumerator InvincibleCoroutine()
    {
        isInvincible = true;
        float timer = 0;

        while (timer < invincibleTime)
        {
            playerRenderer.enabled = !playerRenderer.enabled;
            yield return new WaitForSeconds(0.1f);
            timer += 0.1f;
        }

        playerRenderer.enabled = true;
        isInvincible = false;
    }

    void UpdateLivesUI()
    {
        if (livesText != null)
        {
            livesText.text = "Lives: " + currentLives;
        }
    }
}