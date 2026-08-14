using UnityEngine;

[CreateAssetMenu(fileName = "UpgradeData", menuName = "CarWash/UpgradeData")]
public class UpgradeSystem : ScriptableObject
{
    [Header("Tool Upgrade")]
    public int toolLevel = 0;
    public int toolBaseCost = 150;
    public float toolPowerPerLevel = 0.35f;

    [Header("Bay Upgrade (reward multiplier)")]
    public int bayLevel = 0;
    public int bayBaseCost = 300;
    public float rewardMultiplierPerLevel = 0.25f;

    public int GetToolUpgradeCost() => Mathf.RoundToInt(toolBaseCost * Mathf.Pow(1.5f, toolLevel));
    public int GetBayUpgradeCost() => Mathf.RoundToInt(bayBaseCost * Mathf.Pow(1.5f, bayLevel));

    public void ApplyToolUpgrade()
    {
        toolLevel++;
        Save();
    }

    public void ApplyBayUpgrade()
    {
        bayLevel++;
        Save();
    }

    public float GetToolPowerMultiplier() => 1f + toolLevel * toolPowerPerLevel;
    public float GetRewardMultiplier() => 1f + bayLevel * rewardMultiplierPerLevel;

    const string TOOL_LVL_KEY = "CW_TOOL_LVL";
    const string BAY_LVL_KEY = "CW_BAY_LVL";

    public void Save()
    {
        PlayerPrefs.SetInt(TOOL_LVL_KEY, toolLevel);
        PlayerPrefs.SetInt(BAY_LVL_KEY, bayLevel);
        PlayerPrefs.Save();
    }

    public void Load()
    {
        toolLevel = PlayerPrefs.GetInt(TOOL_LVL_KEY, toolLevel);
        bayLevel = PlayerPrefs.GetInt(BAY_LVL_KEY, bayLevel);
    }
}
