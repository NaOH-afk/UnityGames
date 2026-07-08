using System.Collections;
using System.Collections.Generic;
using UnityEngine;



public class GameControlScript : MonoBehaviour
{

    public GoalScript red;
    public GoalScript blue;
    public GoalScript orange;
    public GoalScript green;
    public GoalScript chaos1;
    //public GoalScript chaos2;

    private bool isGameOver = false;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

        if (red.IsSolved() && blue.IsSolved() && orange.IsSolved() && green.IsSolved()&& chaos1.IsSolved())
        {
            isGameOver = true;
        }
        if(isGameOver && Input.GetKey(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void OnGUI()
    {
        if (isGameOver)
        {
            GUI.Box(new Rect(Screen.width / 2 - 100,
                Screen.height / 2 - 50, 200, 75), "Game Over");

            GUI.Label(new Rect(Screen.width / 2 - 30,
                Screen.height / 2 - 25, 60, 50), "Good Job!");
        }
    }
}