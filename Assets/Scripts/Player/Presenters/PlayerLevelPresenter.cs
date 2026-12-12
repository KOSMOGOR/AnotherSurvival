using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PlayerLevelPresenter : MonoBehaviour
{
    [SerializeField] TMP_Text levelText;
    [SerializeField] Slider xpSlider;

    [Inject] readonly PlayerFacade _playerFacade;

    void Update()
    {
        levelText.SetText("{}", _playerFacade.CurrentLevel);
        xpSlider.value = _playerFacade.CurrentXp / _playerFacade.XpForCurrentLevel;
    }
}
