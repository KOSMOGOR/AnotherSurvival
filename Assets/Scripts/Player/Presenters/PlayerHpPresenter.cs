using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class PlayerHpPresenter : MonoBehaviour
{
    [SerializeField] Slider hpSlider;

    [Inject] readonly PlayerFacade _playerFacade;

    void Update()
    {
        hpSlider.value = _playerFacade.CurrentHp / _playerFacade.MaxHp;
    }
}
