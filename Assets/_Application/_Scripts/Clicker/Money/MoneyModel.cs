using System;
using UnityEngine;

public interface IMoneyModel
{
    int CurrentMoney { get; set; }

    event Action<int> OnMoneyChanged;
}

public class MoneyModel : IMoneyModel
{
    private int _currentMoney;
    
    public int CurrentMoney
    {
        get => _currentMoney;
        set
        {
            _currentMoney = Math.Clamp(value, 0, int.MaxValue);
            OnMoneyChanged?.Invoke(_currentMoney);
        }
    }

    public event Action<int> OnMoneyChanged;
}

