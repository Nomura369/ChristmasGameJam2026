using UnityEngine;
using System.Collections.Generic;

public class HouseSpawner : MonoBehaviour
{
    [Header("房子生成設定")]
    [SerializeField] private GameObject goodHousePrefab;
    [SerializeField] private GameObject badHousePrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3(12.0f, -4.0f, 0f);
    [SerializeField] private float spawnInterval = 3.0f; // 生成間隔距離
    private Transform lastSpawned;
    private Transform houseParent;
    [Header("房子初始化")]
    [SerializeField] private float destroyPosX = -12.0f;
    [Tooltip("GameManager 管理全域捲動速度，在這裡可以微調房子的移動速度")]
    [SerializeField] private float speedMultiplier = 1.0f;

    void Start()
    {
        houseParent = gameObject.transform; // 將生成的房子設為此物件的子物件
    }
    
    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;

        // 當上一個生成的房子已經向左移動超過間隔距離，就生成下一個
        if (lastSpawned == null || transform.position.x - lastSpawned.position.x >= spawnInterval)
        {
            SpawnHouse();
        }
    }

    /// <summary>
    /// 生成房子
    /// </summary>
    private void SpawnHouse()
    {
        // 隨機決定生成的房子 prefab
        GameObject prefabToSpawn = Random.value < 0.5f ? goodHousePrefab : badHousePrefab;
        GameObject newHouse = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity, houseParent);
        lastSpawned = newHouse.transform;

        // 為生成的房子進行初始化
        float speed = GameManager.Instance.CurrentScrollSpeed() * speedMultiplier;
        newHouse.GetComponent<House>().Init(destroyPosX, speed);
    }
}
