using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // 同一個物件的 Player Input 使用 Send Messages 呼叫下方的投擲函式
    [SerializeField] private Transform throwPoint; // 投擲物生成位置
    [SerializeField] private Vector3 throwOffset = new Vector3(0f, 0f, 0f); // 投擲物生成位置的偏移量
    [SerializeField] private Throwable giftPrefab; // 禮物預製物
    [SerializeField] private Throwable coalPrefab; // 煤炭預製物
    [SerializeField] private float throwCooldown = 0.15f; // 共用投擲冷卻時間（秒）
    private float nextThrowTime; // 下次可投擲的時間

    /// <summary>
    /// <para>玩家投擲禮物的操作對應函式</para>
    /// <para>Input System 格式：On + Action 名稱</para>
    /// </summary>
    /// <param name="value"></param>
    public void OnThrowGift(InputValue value)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;
        if (value.isPressed) Throw(giftPrefab);
    }

    /// <summary>
    /// <para>玩家投擲煤炭的操作對應函式</para>
    /// <para>Input System 格式：On + Action 名稱</para>
    /// </summary>
    /// <param name="value"></param>
    public void OnThrowCoal(InputValue value)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;
        if (value.isPressed) Throw(coalPrefab);
    }

    private void Throw(Throwable prefab)
    {
        if (Time.time < nextThrowTime) return;

        Vector3 spawnPosition = throwPoint.position + throwOffset;
        Instantiate(prefab, spawnPosition, Quaternion.identity);
        nextThrowTime = Time.time + throwCooldown;
    }
}
