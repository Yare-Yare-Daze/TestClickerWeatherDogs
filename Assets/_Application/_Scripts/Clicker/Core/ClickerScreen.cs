using System.Collections;
using UnityEngine;
using Zenject;

public class ClickerScreen : Screen
{
    [SerializeField] private ClickerButtonView _clickerButtonView;

    [Inject] private MoneyManager _moneyManager;
    [Inject] private EnergyManager _energyManager;
    [Inject] private GameBalanceConfig _balanceConfig;

    private Coroutine _autoCollectCoroutine;
    private Coroutine _energyRegenCoroutine;

    private void Start()
    {
        _moneyManager.Initialize(_balanceConfig.StartMoney);

        var startEnergy = Mathf.Clamp(_balanceConfig.StartEnergy, 0, _balanceConfig.MaxEnergy);
        _energyManager.Initialize(_balanceConfig.MaxEnergy, startEnergy);
        
        _autoCollectCoroutine = StartCoroutine(AutoCollectRoutine());
        _energyRegenCoroutine = StartCoroutine(EnergyRegenRoutine());
    }

    public override void OnScreenShown()
    {
        CanvasGroup.alpha = 1f;
        CanvasGroup.interactable = true;
        CanvasGroup.blocksRaycasts = true;
        
        if (_clickerButtonView != null)
        {
            _clickerButtonView.OnButtonClicked += OnManualClick;
        }
    }

    public override void OnScreenHidden()
    {
        CanvasGroup.alpha = 0f;
        CanvasGroup.interactable = false;
        CanvasGroup.blocksRaycasts = false;
        
        if (_clickerButtonView != null)
        {
            _clickerButtonView.OnButtonClicked -= OnManualClick;
        }
    }

    private void OnDestroy()
    {
        if (_autoCollectCoroutine != null)
        {
            StopCoroutine(_autoCollectCoroutine);
        }

        if (_energyRegenCoroutine != null)
        {
            StopCoroutine(_energyRegenCoroutine);
        }
    }

    private void OnManualClick()
    {
        TryCollect(_balanceConfig.TapReward, _balanceConfig.TapEnergyCost);
    }

    private IEnumerator AutoCollectRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_balanceConfig.AutoCollectIntervalSeconds);
            TryCollect(_balanceConfig.AutoCollectReward, _balanceConfig.AutoCollectEnergyCost);
        }
    }

    private IEnumerator EnergyRegenRoutine()
    {
        while (true)
        {
            yield return new WaitForSeconds(_balanceConfig.EnergyRegenIntervalSeconds);
            _energyManager.AddEnergy(_balanceConfig.EnergyRegenAmount);
        }
    }

    private bool TryCollect(int reward, int energyCost)
    {
        if (!_energyManager.TrySpendEnergy(energyCost))
        {
            return false;
        }

        _moneyManager.AddMoney(reward);
        _clickerButtonView?.PlayCollectFeedback(reward);
        return true;
    }
}

