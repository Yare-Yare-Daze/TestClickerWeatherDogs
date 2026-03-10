using System;

public class MoneyPresenter : IDisposable
{
    private readonly IMoneyModel _moneyModel;
    private readonly IMoneyView _moneyView;

    public MoneyPresenter(IMoneyModel moneyModel, IMoneyView moneyView)
    {
        _moneyModel = moneyModel;
        _moneyView = moneyView;

        _moneyModel.OnMoneyChanged += OnMoneyChangedHandler;
        _moneyView.UpdateMoney(_moneyModel.CurrentMoney);
    }

    public void Dispose()
    {
        _moneyModel.OnMoneyChanged -= OnMoneyChangedHandler;
    }

    private void OnMoneyChangedHandler(int newMoney)
    {
        _moneyView.UpdateMoney(newMoney);
    }
}

