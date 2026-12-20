using UnityEngine;
using UnityEngine.UI;
using System;

public class TutorialUI : MonoBehaviour
{
    private GameObject tutorialUI; // 教學介面物件，預設開啟
    // TODO：閱讀教學需要的按鈕等 UI 元件
    [SerializeField] private Button completeButton; // 完成教學按鈕
    public static event Action OnTutorialComplete;

    void Start()
    {
        tutorialUI = gameObject;
        
        completeButton.onClick.AddListener(CompleteTutorial);
    }

    private void CompleteTutorial()
    {
        OnTutorialComplete?.Invoke();
        tutorialUI.SetActive(false);
    }
}
