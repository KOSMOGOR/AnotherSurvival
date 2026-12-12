using TMPro;
using UnityEngine;

public class MiniGamePresenter : MonoBehaviour
{
    [SerializeField] TMP_Text timeText;

    IMiniGame miniGame;

    string TimeToText => Mathf.Floor(miniGame.MaxTime - miniGame.TimePassed).ToString();

    void Awake()
    {
        miniGame = GetComponentInParent<IMiniGame>();
    }

    void Update()
    {
        timeText.text = TimeToText;
    }
}
