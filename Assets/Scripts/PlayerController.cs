using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    // TODO：掛有該腳本的物件也要掛 Player Input 元件上去 

    /// <summary>
    /// <para>玩家投擲禮物的操作對應函式</para>
    /// <para>Input System 格式：On + Action 名稱</para>
    /// </summary>
    /// <param name="value"></param>
    public void OnThrowGift(InputValue value)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;
        // TODO：玩家投擲禮物
    }

    /// <summary>
    /// <para>玩家投擲煤炭的操作對應函式</para>
    /// <para>Input System 格式：On + Action 名稱</para>
    /// </summary>
    /// <param name="value"></param>
    public void OnThrowCoal(InputValue value)
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;
        // TODO：玩家投擲煤炭
    }
}
