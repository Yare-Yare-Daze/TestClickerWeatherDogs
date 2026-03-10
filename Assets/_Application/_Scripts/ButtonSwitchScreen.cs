using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Zenject;

[RequireComponent(typeof(Button))]
public class ButtonSwitchScreen : MonoBehaviour
{
    [SerializeField] private ScreenType _screenType;
    
    [Inject] private ScreenNavigationController _screenNavigationController;

    private Button _button;

    private void Start()
    {
        _button = GetComponent<Button>();
        _button.onClick.AddListener(SwitchMenu);
    }

    private void SwitchMenu()
    {
        _screenNavigationController.SwitchTo(_screenType);
    }
}
