using UnityEngine;

public enum ThrowableType { Gift, Coal }

[RequireComponent(typeof(Rigidbody2D))]
public class Throwable : MonoBehaviour
{
    [SerializeField] private ThrowableType throwableType;
    [SerializeField] private Vector2 initialVelocity = new Vector2(4f, -0.5f); // 初速度，X 正值向右，Y 負值向下
    [SerializeField] private float rotationSpeed = -360f; // 自轉角速度（度/秒），負值為順時針
    [SerializeField] private GameObject successEffect; // 投擲成功特效
    [SerializeField] private GameObject missEffect; // 投擲失敗特效
    private bool resolved; // 是否已處理過本次投擲的碰撞

    void Start()
    {
        GameManager.OnGameOver += Clear;

        // 只設定初速度，後續下墜的幅度由 Rigidbody2D 的 Gravity Scale 控制。
        var body = GetComponent<Rigidbody2D>();
        body.linearVelocity = initialVelocity;
        body.angularVelocity = rotationSpeed;
    }

    void OnDestroy()
    {
        GameManager.OnGameOver -= Clear;
    }
    
    /// <summary>
    /// 遊戲結束時清除所有尚未銷毀的投擲物
    /// </summary>
    private void Clear() => Destroy(gameObject);

    // 交給 ResolveToss 處理觸發與碰撞，並傳入對方的碰撞器
    private void OnTriggerEnter2D(Collider2D other) => ResolveToss(other);
    private void OnCollisionEnter2D(Collision2D collision) => ResolveToss(collision.collider);

    private void ResolveToss(Collider2D other)
    {
        // 忽略重複碰撞、遊戲結束後的碰撞，以及投擲物之間的碰撞。
        if (resolved || !GameManager.Instance.IsGameActive() || other.GetComponentInParent<Throwable>()) return;
        // Destroy 不會立即移除物件，先標記以免同一幀內重複計分。
        resolved = true;
        // 煙囪可能掛在子物件上，因此從碰撞體本身往上找房屋。
        var house = other.GetComponentInParent<House>();
        // 找不到房屋就視為失敗。找到時由房屋判斷煙囪、種類與接收狀態，成功才加分。
        bool success = house && house.TryReceive(other, throwableType);
        var effect = success ? successEffect : missEffect;
        // 有指定特效才生成，並在 5 秒後銷毀特效物件。
        if (effect) Destroy(Instantiate(effect, transform.position, Quaternion.identity), 5f);
        // 無論投擲成功或失敗，都銷毀投擲物。
        Destroy(gameObject);
    }

    private void Update()
    {
        // 若未碰到任何物件，掉到世界座標 Y = -6 以下時提前銷毀。
        if (transform.position.y < -6f) Destroy(gameObject);
    }
}
