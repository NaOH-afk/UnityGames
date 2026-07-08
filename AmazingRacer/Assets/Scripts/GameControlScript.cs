using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameControlScript : MonoBehaviour
{
    private float time = 0;
    private bool isRunning = true;
    private bool isFinished = false;

    public Transform spawnPoint;
    public GameObject player;

    private void InitLevel()
    {
        time = 0;
        isRunning = true;
        isFinished = false;

        // 锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // --------------------------
        // 【终极强制传送】
        // 无视任何控制器，直接瞬移！
        // --------------------------
        if (player != null && spawnPoint != null)
        {
            player.GetComponent<CharacterController>().enabled = false;
            player.transform.position = spawnPoint.position;
            player.transform.rotation = spawnPoint.rotation;
            player.GetComponent<CharacterController>().enabled = true;

            if (player.GetComponent<Rigidbody>())
            {
                player.GetComponent<Rigidbody>().velocity = Vector3.zero;
                player.GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
            }
        }

        Debug.Log("【强制传送成功】角色回到出生点！！！");
    }

    void Start()
    {
        InitLevel();
    }

    void Update()
    {
        if (isRunning)
            time += Time.deltaTime;
    }

    public void FinishedGame()
    {
        isRunning = false;
        isFinished = true;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    public void OnPlayerRespawn()
    {
        isRunning = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void OnGUI()
    {
        if (!isRunning)
        {
            string message = isFinished ? "Click to Play Again" : "Click to Play";
            Rect playButtonRect = new Rect(Screen.width / 2 - 100, Screen.height / 2 + 50, 200, 50);

            if (GUI.Button(playButtonRect, message))
            {
                Debug.Log("按钮点击成功！");
                InitLevel();
            }
        }

        if (isFinished)
        {
            GUI.Box(new Rect(Screen.width / 2 - 80, Screen.height / 2 - 50, 160, 50), "Your Time Was");
            GUI.Label(new Rect(Screen.width / 2 - 15, Screen.height / 2 - 30, 30, 40), ((int)time).ToString());
        }
        else if (isRunning)
        {
            GUI.Box(new Rect(Screen.width / 2 - 80, Screen.height - 115, 160, 40), "Your Time Is");
            GUI.Label(new Rect(Screen.width / 2 - 15, Screen.height - 100, 30, 30), ((int)time).ToString());
        }
    }
}