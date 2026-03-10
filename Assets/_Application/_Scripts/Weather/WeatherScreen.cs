using System;
using System.Threading;
using System.Threading.Tasks;
using UnityEngine;
using Zenject;

public class WeatherScreen : Screen
{
    private const string OwnerId = "weather";

    [SerializeField] private WeatherView _weatherView;
    [SerializeField] private float _pollIntervalSeconds = 5f;

    [Inject] private IRequestQueue _requestQueue;
    [Inject] private IWeatherService _weatherService;

    private CancellationTokenSource _visibilityCts;

    private void Start()
    {
        
    }

    public override void OnScreenShown()
    {
        CanvasGroup.alpha = 1f;
        CanvasGroup.interactable = true;
        CanvasGroup.blocksRaycasts = true;
        
        _visibilityCts = new CancellationTokenSource();
        _ = PollWeatherLoop(_visibilityCts.Token);
    }

    public override void OnScreenHidden()
    {
        CanvasGroup.alpha = 0f;
        CanvasGroup.interactable = false;
        CanvasGroup.blocksRaycasts = false;
        
        _visibilityCts?.Cancel();
        _visibilityCts?.Dispose();
        _visibilityCts = null;

        _requestQueue.CancelOwner(OwnerId);
        _weatherView?.SetLoading(false);
    }

    private async Task PollWeatherLoop(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            _weatherView?.SetLoading(true);

            try
            {
                var weather = await _requestQueue.Enqueue(OwnerId, requestToken => _weatherService.GetCurrentWeatherAsync(requestToken));

                if (token.IsCancellationRequested)
                {
                    break;
                }

                _weatherView?.ShowWeather(weather);
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception exception)
            {
                _weatherView?.ShowError($"Ошибка загрузки погоды: {exception.Message}");
            }
            finally
            {
                _weatherView?.SetLoading(false);
            }

            try
            {
                await Task.Delay(TimeSpan.FromSeconds(_pollIntervalSeconds), token);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }
    }
}

