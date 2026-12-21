using UnityEngine;

public enum HouseType { Good, Bad }

public class House : MonoBehaviour
{
    // 移動用參數
    [SerializeField] private float destroyPosX = -12.0f;
    [Tooltip("GameManager 管理全域捲動速度，在這裡可以微調房子的移動速度")]
    [SerializeField] private float speedMultiplier = 1.0f;
    // 房子分類與煙囪碰撞器
    [SerializeField] private HouseType houseType;
    [SerializeField] private Collider2D chimneyCollider;
    public bool HasReceived { get; private set; } // 是否已收到正確的投擲物
    
    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;

        // 向左滾動房子
        float speed = GameManager.Instance.CurrentScrollSpeed() * speedMultiplier;
        transform.position += speed * Time.deltaTime * Vector3.left;

        // 當房子移動超過 destroyPosX 位置時，銷毀房子
        if (transform.position.x <= destroyPosX)
        {
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// 每棟房子只在第一次投對煙囪時加分，投錯仍可補投。
    /// </summary>
    /// <param name="hit"></param>
    /// <param name="item"></param>
    /// <returns></returns>
    public bool TryReceive(Collider2D hit, ThrowableType item)
    {
        if (HasReceived || hit == null || hit != chimneyCollider) return false;
        if (!GameManager.Instance.IsGameActive()) return false;

        bool goodHousewithGift = houseType == HouseType.Good && item == ThrowableType.Gift;
        bool badHousewithCoal = houseType == HouseType.Bad && item == ThrowableType.Coal;
        if (!goodHousewithGift && !badHousewithCoal) return false;

        HasReceived = true; // TODO：更新房子外觀
        GameManager.Instance.AddScore();
        return true;
    }
}
