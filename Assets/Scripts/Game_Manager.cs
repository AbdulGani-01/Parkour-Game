using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

public enum Gamestate
{   
    start,
    playing,
    gameover
}
public class Game_Manager : MonoBehaviour
{
    public GameObject Icon;
    public GameObject Panel;
    public Transform BG_parent;
    public GameObject BG;
    public GameObject Menu_panel;
    public GameObject Menu_Button;
    public GameObject Blackscreen;
    public GameObject Home;
    public Gamestate state;
    public bool Gamestart = false;
    public GameObject Starttext;
    public GameObject StartButton;
    public GameObject GameOverText;
    public GameObject RestartButton;
    public GameObject player;
    public int score = 0;
    public TextMeshProUGUI Score;
    public bool isGameOver = false;
    public GameObject Prefabs;
    private float Timer;
    private float timer;
    public TextMeshProUGUI high_score;
    private int High_Score;
    public Transform obstacleParent;
    private Vector2 Spawnpos = new Vector2(11f, -3.6f);
    private Vector2 Spawnpos1 = new Vector2(11f, 3.6f);
    private GameObject CurrentBG;


    public void Score_Count()
    {
        score++;
        Score.text = "" + score;
    }

    void Start()
    {
        High_Score = PlayerPrefs.GetInt("HighScore", 0);
        Time.timeScale = 0f;
        Starttext.SetActive(true);
        StartButton.SetActive(true);
        GameOverText.SetActive(false);
        RestartButton.SetActive(false);
        Blackscreen.SetActive(true);
        Home.SetActive(false);
        Menu_panel.SetActive(false);
        Menu_Button.SetActive(false);
        CurrentBG = Instantiate(BG, new Vector2(17f, -0.6f), Quaternion.identity, BG_parent);
        Icon.SetActive(true);
        Panel.SetActive(false);
    }

    public void StartGame()
    {
        Menu_Button.SetActive(true);
        Blackscreen.SetActive(false);
        Time.timeScale = 1f;
        Gamestart = true;
        Starttext.SetActive(false);
        StartButton.SetActive(false);
        state = Gamestate.playing;
        Icon.SetActive(false);
    }
    public void Update()
    {
        Timer += Time.deltaTime;
        timer += Time.deltaTime;

        if (Timer >= 2f)
        {
            Instantiate(Prefabs, Spawnpos, Quaternion.identity, obstacleParent);
            Timer = 0;
        }

        if (timer >= 3f)
        {
            Instantiate(Prefabs, Spawnpos1, Quaternion.Euler(0, 0, 180), obstacleParent);
            timer = 1f;
        }

        if (Gamestart)
        {
            Starttext.SetActive(false);
            StartButton.SetActive(false);
        }

        if (CurrentBG.transform.position.x <= -17f)
            CurrentBG = Instantiate(BG, new Vector2(36f, -0.6f), Quaternion.identity, obstacleParent);
    }
    public void GameOver()
    {
        if (High_Score <= score)
        {
            High_Score = score;
            PlayerPrefs.SetInt("HighScore", High_Score);
            PlayerPrefs.Save();
        }
        high_score.text = "High Score :" + High_Score;
        Home.SetActive(true);
        Blackscreen.SetActive(true);
        Time.timeScale = 0f;
        isGameOver = true;

        Debug.Log(GameOverText);
        Debug.Log(RestartButton);

        GameOverText.gameObject.SetActive(true);
        RestartButton.gameObject.SetActive(true);

        Gamestart = false;
        state = Gamestate.gameover;
    }

    public void RestartGame()
    {
        foreach (Transform obstacle in obstacleParent)
            Destroy(obstacle.gameObject);

        foreach (Transform bg in BG_parent)
            Destroy(bg.gameObject);
        
        CurrentBG = Instantiate(BG, new Vector2(17f, -0.6f), Quaternion.identity, BG_parent);
        Menu_panel.SetActive(false);
        Blackscreen.SetActive(false);
        Home.SetActive(false);
        Timer = 0f;
        timer = 0f;
        player.transform.rotation = Quaternion.identity;
        player.transform.position = new Vector2(0, -3f);
        Gamestart = true;
        GameOverText.SetActive(false);
        RestartButton.SetActive(false);
        state = Gamestate.playing;
        Prefabs.transform.position = new Vector2(10, -4.2f);
        Time.timeScale = 1.0f;
        score = 0;
        Score.text = "" + 0;
        player.transform.rotation = Quaternion.identity;
        Rigidbody2D rb = FindAnyObjectByType<Player_Controller>().rb;
        rb.gravityScale = Mathf.Abs(rb.gravityScale);
    }

    public void Click_Home()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void Menu()
    {
        if (state != Gamestate.gameover)
        {
            Time.timeScale = 0f;
            Menu_panel.SetActive(true);
            Blackscreen.SetActive(true);
        }
    }

    public void Resume()
    {
        Time.timeScale = 1f;
        Menu_panel.SetActive(false);
        Blackscreen.SetActive(false);
    }

    public void Icon_clicked()
    {
        Panel.SetActive(true);
    }

    public void Gotit_Clicked()
    {
        Panel.SetActive(false);
    }

    public void Exit()
    {
        Debug.Log("Exit_Game!");
        Application.Quit();
    }
}