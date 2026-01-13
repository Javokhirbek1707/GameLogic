using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class SpawnManager : MonoBehaviour
{
    private static SpawnManager _instance;
    public static SpawnManager Instance
    {
        get
        {
            if (_instance == null)
                Debug.LogError("SpawnManager is NULL");

            return _instance;
        }
    }

    [SerializeField]
    private Transform _spawnPoint;

    void Awake()
    {
        _instance = this;
        
    }

    public void StartSpawning()
    {
        StartCoroutine(SpawnRoutine());
    }

    IEnumerator SpawnRoutine()
    {
        while (!GameManager.Instance.IsGameOver)
        {
            GameObject enemyAI = Pool_Manager.Instance.RequestAI();

            var agent = enemyAI.GetComponent<NavMeshAgent>();

            if (agent != null)
            {
                agent.enabled = false;
                enemyAI.transform.position = _spawnPoint.position;
                enemyAI.transform.rotation = _spawnPoint.rotation;
                agent.enabled = true;
                agent.Warp(_spawnPoint.position);
            }
            else
            {
                enemyAI.transform.position = _spawnPoint.position;
                enemyAI.transform.rotation = _spawnPoint.rotation;
            }

            enemyAI.SetActive(true);

            yield return new WaitForSeconds(5f);
        }
    }
}
