using UnityEngine;
using UnityEngine.UI;

public class DebugMiniGame : MiniGame
{
    [SerializeField] Button completeButton;
    [SerializeField] Button failButton;

    void Start()
    {
        completeButton.onClick.AddListener(() => SetCompleted(true));
        failButton.onClick.AddListener(() => SetCompleted(false));
    }
}
