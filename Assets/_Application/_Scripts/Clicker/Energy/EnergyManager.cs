using UnityEngine;

public class EnergyManager : MonoBehaviour
{
    [SerializeField] private EnergyView _energyView;

    private EnergyPresenter _energyPresenter;
    private IEnergyModel _energyModel;

    private void Awake()
    {
        _energyModel = new EnergyModel();
        _energyPresenter = new EnergyPresenter(_energyModel, _energyView);
    }

    private void OnDestroy()
    {
        _energyPresenter?.Dispose();
    }

    public int CurrentEnergy => _energyModel.CurrentEnergy;

    public void Initialize(int maxEnergy, int startEnergy)
    {
        _energyModel.MaxEnergy = maxEnergy;
        _energyModel.CurrentEnergy = startEnergy;
    }

    public bool TrySpendEnergy(int amount)
    {
        if (amount <= 0)
        {
            return true;
        }

        if (_energyModel.CurrentEnergy < amount)
        {
            return false;
        }

        _energyModel.CurrentEnergy -= amount;
        return true;
    }

    public void AddEnergy(int amount)
    {
        if (amount <= 0)
        {
            return;
        }

        _energyModel.CurrentEnergy += amount;
    }
}

