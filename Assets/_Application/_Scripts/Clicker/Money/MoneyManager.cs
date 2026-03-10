using UnityEngine;

public class MoneyManager : MonoBehaviour
{
    [SerializeField] private MoneyView _moneyView;

    private MoneyPresenter _moneyPresenter;
    private IMoneyModel _moneyModel;

    private void Awake()
    {
        _moneyModel = new MoneyModel();
        _moneyPresenter = new MoneyPresenter(_moneyModel, _moneyView);
    }

    private void OnDestroy()
    {
        _moneyPresenter?.Dispose();
    }

    public int MoneyValue
    {
        get => _moneyModel.CurrentMoney;
        set => _moneyModel.CurrentMoney = value;
    }

    public void Initialize(int startMoney)
    {
        MoneyValue = startMoney;
    }

    public void AddMoney(int delta)
    {
        MoneyValue += delta;
    }
}

