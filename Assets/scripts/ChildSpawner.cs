using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using TMPro;

public class ChildSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] enemyPrefab;
    [SerializeField] private GameObject[] spawnPoints;
    public TextMeshProUGUI scoreText;

    private List<GameObject> spawnedEnemies = new List<GameObject>();
    private float childSpawnChangeTime = 0.5f;
    private float spawnInterval = 5f;
    private int houseLevel = 0;
    private int spawTimer = 5;
    public int currentScore = 0;

    private bool isSpawning = false;

    void Start()
    {
         StartCoroutine(SpawnEnemiesCoroutine(0f));
    }

    private IEnumerator SpawnEnemiesCoroutine(float timer)
    {

        yield return new WaitForSeconds(timer);

        SpawnEnemies();

        float adjustediTmer = Mathf.Max(1f, spawTimer - houseLevel * 0.5f);
        StartCoroutine(SpawnEnemiesCoroutine(adjustediTmer));


        // for (int i = 0; i < spawnPoints.Length; i++)
        // {
        //     Spaw spawData = spawnPoints[i].GetComponent<Spaw>();
        //     float scale = 1f;
        //     if (spawData != null)
        //     {
        //         scale = spawData.scale;
        //     }

        //     int randomIndex = Random.Range(0, enemyPrefab.Length);
        //     GameObject enemy = Instantiate(
        //         enemyPrefab[randomIndex],
        //         spawnPoints[i].transform.position,
        //         Quaternion.identity,
        //         spawnPoints[i].transform
        //     );

        //     enemy.transform.localScale = new Vector3(scale, scale, scale);

        //     spawnedEnemies.Add(enemy);
        // }
    }

    private void SpawnEnemies()
    {
       GameObject lastSpawnPoint = spawnPoints[spawnPoints.Length - 1];

       if (IsSpawnPointFree(lastSpawnPoint))
        {
            SpawnEnemyAt(lastSpawnPoint, spawnPoints);
        }
    }

    private bool IsSpawnPointFree(GameObject spawnPoint)
    {
        if(spawnPoint.transform.childCount > 0)
        {
            return false;
        }

        return true;
    }

    private void SpawnEnemyAt(GameObject spawnPoint, GameObject[] spawPoints)
    {
        Spaw spawData = spawnPoint.GetComponent<Spaw>();
        float scale = spawData != null ? spawData.scale : 1f;

        int randomIndex = Random.Range(0, enemyPrefab.Length);
        GameObject enemy = Instantiate(
            enemyPrefab[randomIndex],
            spawnPoint.transform.position,
            Quaternion.identity,
            spawnPoint.transform
        );

        if(spawData){
            StartCoroutine(spawData.ChangeChildSpawner(childSpawnChangeTime, spawnPoint, spawPoints));
        }

        enemy.transform.localScale = new Vector3(scale, scale, scale);
        spawnedEnemies.Add(enemy);
    }

    public void CheckSpawEnemies(GameObject enemy)
    {
        spawnedEnemies.Remove(enemy);

        cheeckAllSpawnersFree();
    }

    private void cheeckAllSpawnersFree(){
        foreach(GameObject spaw in spawnPoints){
            if(spaw.transform.childCount > 0){
                Spaw spawData = spaw.GetComponent<Spaw>();
                StartCoroutine(spawData.ChangeChildSpawner(childSpawnChangeTime, spaw, spawnPoints));
            }
        }
    }

    public bool checkIsFrontChilds(GameObject currentChild){
        for(int i = 0; i <=2; i++){
            GameObject spaw = spawnPoints[i];
            if(spaw.transform.childCount > 0){
                GameObject child = spaw.transform.GetChild(0).gameObject;
                if(child == currentChild){
                    return true;
                }
            }
        }
        return false;
    }
}
