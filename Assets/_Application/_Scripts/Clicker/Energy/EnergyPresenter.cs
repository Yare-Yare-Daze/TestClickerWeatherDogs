using System;

public class EnergyPresenter : IDisposable
{
    private readonly IEnergyModel _energyModel;
    private readonly IEnergyView _energyView;

    public EnergyPresenter(IEnergyModel energyModel, IEnergyView energyView)
    {
        _energyModel = energyModel;
        _energyView = energyView;

        _energyModel.OnEnergyChanged += OnEnergyChanged;
        _energyView.UpdateEnergy(_energyModel.CurrentEnergy, _energyModel.MaxEnergy);
    }

    public void Dispose()
    {
        _energyModel.OnEnergyChanged -= OnEnergyChanged;
    }

    private void OnEnergyChanged(int currentEnergy, int maxEnergy)
    {
        _energyView.UpdateEnergy(currentEnergy, maxEnergy);
    }
}

