using TMPro;
using UnityEngine;

public interface IEnergyView
{
    void UpdateEnergy(int currentEnergy, int maxEnergy);
}

public class EnergyView : MonoBehaviour, IEnergyView
{
    [SerializeField] private TMP_Text _energyText;

    public void UpdateEnergy(int currentEnergy, int maxEnergy)
    {
        if (_energyText == null)
        {
            return;
        }

        _energyText.text = $"{currentEnergy}/{maxEnergy}";
    }
}

