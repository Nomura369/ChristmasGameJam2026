using UnityEngine;
using UnityEngine.UI;
using System;

[RequireComponent(typeof(Button))]
public class StartButton : MonoBehaviour
{
    private Button startButton;
    public static event Action OnEnterGame;

    void Start()
    {
        startButton = GetComponent<Button>();
        startButton.onClick.AddListener(EnterGame);
    }

    private void EnterGame()
    {
        OnEnterGame?.Invoke();
    }
}
