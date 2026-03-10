using UnityEngine;

[CreateAssetMenu(fileName = "GameBalanceConfig", menuName = "Config/Game Balance")]
public class GameBalanceConfig : ScriptableObject
{
    [Header("Economy")]
    [Min(1)] public int TapReward = 1;
    [Min(1)] public int TapEnergyCost = 1;
    [Min(1)] public int AutoCollectReward = 1;
    [Min(1)] public int AutoCollectEnergyCost = 1;

    [Header("Timing")]
    [Min(0.1f)] public float AutoCollectIntervalSeconds = 3f;
    [Min(0.1f)] public float EnergyRegenIntervalSeconds = 10f;

    [Header("Energy")]
    [Min(1)] public int EnergyRegenAmount = 10;
    [Min(1)] public int MaxEnergy = 1000;

    [Header("Start")]
    [Min(0)] public int StartMoney = 0;
    [Min(0)] public int StartEnergy = 1000;
}

