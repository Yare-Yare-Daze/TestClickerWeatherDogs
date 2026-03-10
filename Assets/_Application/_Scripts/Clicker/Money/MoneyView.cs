using TMPro;
using UnityEngine;

public interface IMoneyView
{
    void UpdateMoney(int money);
}

public class MoneyView : MonoBehaviour, IMoneyView
{
    [SerializeField] private TMP_Text _moneyText;

    public void UpdateMoney(int money)
    {
        if (_moneyText == null)
        {
            return;
        }

        _moneyText.text = money.ToString();
    }
}

