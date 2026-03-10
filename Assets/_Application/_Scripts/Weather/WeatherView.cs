using TMPro;
using UnityEngine;

public class WeatherView : MonoBehaviour
{
    [SerializeField] private TMP_Text _weatherText;
    [SerializeField] private TMP_Text _iconUrlText;
    [SerializeField] private GameObject _loader;

    public void SetLoading(bool isActive)
    {
        if (_loader != null)
        {
            _loader.SetActive(isActive);
        }
    }

    public void ShowWeather(WeatherInfo weather)
    {
        if (_weatherText != null)
        {
            _weatherText.text = weather.Label;
        }

        if (_iconUrlText != null)
        {
            _iconUrlText.text = weather.IconUrl;
        }
    }

    public void ShowError(string message)
    {
        if (_weatherText != null)
        {
            _weatherText.text = message;
        }
    }
}

