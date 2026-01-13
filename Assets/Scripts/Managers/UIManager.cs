using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UIElements;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    private static UIManager _instance;
    public static UIManager Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("UIManager is NULL!");

            return _instance;
        }
    }

    private int _score;
    private int _killedEnemy = 0;
    private int _winCount = 20;

    void Awake()
    {
        _instance = this;
        _score = 0;
        UpdateScoreText();
    }

    [SerializeField]
    private TMP_Text _scoreCount;
    [SerializeField]
    private TMP_Text _ammoCount;
    [SerializeField]
    private TMP_Text _aiCount;
    [SerializeField]
    private TMP_Text _timeRemaining;
    [SerializeField]
    private TMP_Text _warningText;
    [SerializeField]
    private TMP_Text _gameOverText;
    [SerializeField]
    private TMP_Text _loseText;
    [SerializeField]
    private TMP_Text _winText;
    [SerializeField]
    private TMP_Text _restartText;
    [SerializeField]
    private TMP_Text _infoText;


    private void Start()
    {
        StartCoroutine(InfoText());
    }

    IEnumerator InfoText()
    {
        yield return new WaitForSeconds(4f);
        _infoText.gameObject.SetActive(false);
    }
    public void UpdateScore(int amount)
    {
        _score += amount;           
        UpdateScoreText();
    }

    private void UpdateScoreText()
    {
        _scoreCount.SetText(_score.ToString());
    }

    public void UpdateAmmoCount(int ammo)
    {
        _ammoCount.SetText(ammo.ToString());
    }

    public void UpdateAICount(int ai)
    {
        Debug.Log("AI COUNT UI UPDATED: " + ai);
        _aiCount.SetText(ai.ToString());
    }

    public void UpdateTimeRemaining(float timeRemaining, bool spawnStarted)
    {
        if (spawnStarted == false)
        {
            _warningText.enabled = false;
            float minutes = Mathf.FloorToInt(timeRemaining / 60);
            float seconds = Mathf.FloorToInt(timeRemaining % 60);
            _timeRemaining.SetText("{0:00}:{1:00}", minutes, seconds);
        }
        else
        {
            _timeRemaining.enabled = false;
            _warningText.enabled = true;
        }
    }
    
    public void KilledEnemy()
    {
        _killedEnemy++;
        UpdateAICount(_killedEnemy);
        if(_killedEnemy >= _winCount)
        {
            GameWinner();
        }
    }

    public void GameOverSquences()
    {
        GameManager.Instance.GameOver();
        _gameOverText.gameObject.SetActive(true);
        StartCoroutine(GameOverFlickerRoutine());
        _restartText.gameObject.SetActive(true);
        _warningText.gameObject.SetActive(false);
    }

    IEnumerator GameOverFlickerRoutine()
    {
        while (true)
        {
            _gameOverText.text = "GAME OVER";
            yield return new WaitForSeconds(0.5f);
            _gameOverText.text = "";
            yield return new WaitForSeconds(0.5f);
        }
    }

    public void GameWinner()
    {
        _timeRemaining.SetText("{--:--}");
        _winText.gameObject.SetActive(true);
        GameOverSquences();
    }
    public void GameLose()
    {
        _timeRemaining.SetText("{--:--}"); 
        _loseText.gameObject.SetActive(true);
        GameOverSquences();
    }
}
