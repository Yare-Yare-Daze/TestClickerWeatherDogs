using System;

public interface IEnergyModel
{
    int CurrentEnergy { get; set; }
    int MaxEnergy { get; set; }

    event Action<int, int> OnEnergyChanged;
}

public class EnergyModel : IEnergyModel
{
    private int _currentEnergy;
    private int _maxEnergy;

    public int CurrentEnergy
    {
        get => _currentEnergy;
        set
        {
            _currentEnergy = Math.Clamp(value, 0, MaxEnergy);
            OnEnergyChanged?.Invoke(_currentEnergy, MaxEnergy);
        }
    }

    public int MaxEnergy
    {
        get => _maxEnergy;
        set
        {
            _maxEnergy = Math.Clamp(value, 1, int.MaxValue);
            _currentEnergy = Math.Clamp(_currentEnergy, 0, _maxEnergy);
            OnEnergyChanged?.Invoke(_currentEnergy, _maxEnergy);
        }
    }

    public event Action<int, int> OnEnergyChanged;
}

