using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public enum ScreenType
{
    None = -1,
    Clicker,
    Weather,
    Dogs
}

public class ScreenNavigationController : MonoBehaviour
{
    [SerializeField] private List<Screen> _screens;
    [SerializeField] private ScreenType _defaultScreenType;

    private ScreenType _currentScreenType = ScreenType.None;

    private void Start()
    {
        foreach (var screen in _screens)
        {
            screen.OnScreenHidden();
        }
        
        SwitchTo(_defaultScreenType);
    }

    public void SwitchTo(ScreenType screenType)
    {
        if (_screens == null || _screens.Count == 0)
        {
            Debug.LogWarning("No screens found");
            return;
        }
        
        if (screenType == _currentScreenType)
        {
            Debug.LogWarning("Same screen found");
            return;
        }

        if (_currentScreenType >= 0)
        {
            var previous = _screens[(int)_currentScreenType];
            previous?.OnScreenHidden();

            if (previous?.CanvasGroup != null)
            {
                previous.CanvasGroup.alpha = 0f;
                previous.CanvasGroup.interactable = false;
            }
        }

        _currentScreenType = screenType;
        var current = _screens[(int)_currentScreenType];

        if (current.CanvasGroup != null)
        {
            current.CanvasGroup.alpha = 1f;
            current.CanvasGroup.interactable = true;
        }

        current.OnScreenShown();
    }
}

