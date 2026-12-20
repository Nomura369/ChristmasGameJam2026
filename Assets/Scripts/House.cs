using UnityEngine;

public enum HouseType { Good, Bad }

public class House : MonoBehaviour
{
    // 移動用參數
    private float destroyPosX;
    private float speed;
    // 房子分類與煙囪碰撞器
    [SerializeField] private HouseType houseType;
    [SerializeField] private Collider2D chimneyCollider;

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;

        // 向左滾動房子
        transform.position += speed * Time.deltaTime * Vector3.left;

        // 當房子移動超過 destroyPosX 位置時，銷毀房子
        if (transform.position.x <= destroyPosX)
        {
            Destroy(gameObject);
        }
    }

    public void Init(float destroyPosX, float speed)
    {
        this.destroyPosX = destroyPosX;
        this.speed = speed;
    }

    // TODO：若禮物投進正確的煙囪，則加分；若投進錯誤的煙囪，則扣分
}
