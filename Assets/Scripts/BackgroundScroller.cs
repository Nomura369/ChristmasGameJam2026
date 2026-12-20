using UnityEngine;
using System.Collections.Generic;

public class BackgroundScroller : MonoBehaviour
{
    [SerializeField] private List<SpriteRenderer> backgrounds;
    [Tooltip("GameManager 管理全域捲動速度，在這裡可以微調背景的移動速度")]
    [SerializeField] private float speedMultiplier = 1.0f; 
    private float backgroundWidth;
    private Camera mainCamera;

    void Start()
    {
        mainCamera = Camera.main;
        backgroundWidth = backgrounds[0].bounds.size.x;
    }

    void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive()) return;

        float speed = GameManager.Instance.CurrentScrollSpeed() * speedMultiplier;
        MoveBackgrounds(speed);
        
        LoopBackgrounds();
    }

    /// <summary>
    /// 移動所有背景
    /// </summary>
    /// <param name="speed">移動速度</param>
    private void MoveBackgrounds(float speed)
    {
        foreach (var background in backgrounds)
        {
            background.transform.position +=
                speed * Time.deltaTime * Vector3.left;
        }
    }

    /// <summary>
    /// 將離開畫面的背景移到最右側，重新向左捲動，形成無限循環的效果
    /// </summary>
    private void LoopBackgrounds()
    {
        // 計算攝影機左邊界的世界座標
        float cameraLeft = mainCamera.transform.position.x
            - mainCamera.orthographicSize * mainCamera.aspect;

        foreach (var background in backgrounds)
        {
            if (background.bounds.max.x <= cameraLeft)
            {
                background.transform.position +=
                    backgrounds.Count * backgroundWidth * Vector3.right;
            }
        }
    }
}
