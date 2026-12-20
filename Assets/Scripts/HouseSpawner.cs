using UnityEngine;

public class HouseSpawner : MonoBehaviour
{
    [Header("房子生成設定")]
    [SerializeField] private GameObject goodHousePrefab;
    [SerializeField] private GameObject badHousePrefab;
    [SerializeField] private Vector3 spawnPosition = new Vector3(12.0f, -4.0f, 0f);
    [SerializeField] private float spawnInterval = 3.0f; // 生成間隔距離
    private Transform lastSpawned;
    private Transform houseParent;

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
    }
}
