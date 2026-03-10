using UnityEngine;
using Zenject;

public class GameMonoInstaller : MonoInstaller
{
    [SerializeField] private AudioManager _audioManager;
    [SerializeField] private MoneyManager _moneyManager;
    [SerializeField] private EnergyManager _energyManager;
    [SerializeField] private ScreenNavigationController _screenNavigationController;
    [SerializeField] private RequestQueueBehaviour _requestQueue;
    [SerializeField] private GameBalanceConfig _balanceConfig;

    public override void InstallBindings()
    {
        Container.Bind<AudioManager>().FromInstance(_audioManager).NonLazy();
        Container.Bind<ScreenNavigationController>().FromInstance(_screenNavigationController).NonLazy();
        Container.Bind<MoneyManager>().FromInstance(_moneyManager).NonLazy();
        Container.Bind<EnergyManager>().FromInstance(_energyManager).NonLazy();

        Container.Bind<GameBalanceConfig>().FromInstance(_balanceConfig).AsSingle();
        Container.Bind<IRequestQueue>().FromInstance(_requestQueue).AsSingle();

        Container.Bind<IWeatherService>().To<WeatherService>().AsSingle();
        Container.Bind<IDogService>().To<DogService>().AsSingle();
    }
}


