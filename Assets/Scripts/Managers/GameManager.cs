using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager _instance;
    public static GameManager Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("Game Manager is NULL!");

            return _instance;
        }
    }

    void Awake()
    {
        _instance = this;
    }

    [SerializeField]
    private float _timer = 60f;
    [SerializeField]
    private bool _isTimerRunning = true;
    [SerializeField]
    private bool _isGameOver;

    [SerializeField] 
    private int _maxEscapedEnemies = 10;
    private int _escapedEnemies = 0;

    public bool IsGameOver => _isGameOver;

    void Start()
    {
        SpawnManager.Instance.StartSpawning();
    }

    
    void Update()
    {
        if (_isTimerRunning == true)
        {
            if (_timer >= 0)
            {
                _timer -= Time.deltaTime;
                UIManager.Instance.UpdateTimeRemaining(_timer, false);
            }
            else
            {
                Debug.Log("Timer has hit 0");
                _timer = 0;
                UIManager.Instance.UpdateTimeRemaining(_timer, true);
                _isTimerRunning = false;
                StartCoroutine(GameOverRoutine());
            }
        }

        if (Input.GetKeyDown(KeyCode.R) && _isGameOver == true)
        {
            SceneManager.LoadScene(0);
        }
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    public void GameOver()
    {
        _isGameOver = true;
    }

    IEnumerator GameOverRoutine()
    {
        yield return new WaitForSeconds(3f);
        GameOver();
        UIManager.Instance.GameLose();
    }

    public void EnemyEscaped()
    {
        if (_isGameOver) return;

        _escapedEnemies++;
        Debug.Log($"Enemy Escaped: {_escapedEnemies}/{_maxEscapedEnemies}");

        if (_escapedEnemies >= _maxEscapedEnemies)
        {
            _isGameOver = true;      
            _isTimerRunning = false; 
            StopAllCoroutines();    
            UIManager.Instance.GameLose();
        }
    }
}
