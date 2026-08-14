using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TextMeshProUGUI moneyText;
    public Slider dirtSlider; // shows cleaned percent

    public Button upgradeToolButton;
    public TextMeshProUGUI upgradeToolCostText;
    public Button upgradeBayButton;
    public TextMeshProUGUI upgradeBayCostText;

    public UpgradeSystem upgradeData;
    public CarDirt3D car;

    void Start()
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.OnMoneyChanged += UpdateMoneyUI;
        }
        if (upgradeData != null) upgradeData.Load();
        UpdateAll();
        if (car != null) car.OnCarFullyCleaned += OnCarCleaned;

        // Wire buttons
        if (upgradeToolButton != null) upgradeToolButton.onClick.AddListener(BuyToolUpgrade);
        if (upgradeBayButton != null) upgradeBayButton.onClick.AddListener(BuyBayUpgrade);
    }

    void Update()
    {
        if (car != null && dirtSlider != null)
            dirtSlider.value = 1f - car.GetDirtPercent(); // slider shows cleaned percent
    }

    void UpdateMoneyUI(int money)
    {
        if (moneyText) moneyText.text = $"$ {money}";
        UpdateUpgradeCostTexts();
    }

    public void UpdateAll()
    {
        UpdateMoneyUI(GameManager.Instance != null ? GameManager.Instance.money : 0);
        UpdateUpgradeCostTexts();
        ApplyUpgradeEffectsToGame();
    }

    void UpdateUpgradeCostTexts()
    {
        if (upgradeToolCostText != null)
            upgradeToolCostText.text = upgradeData != null ? upgradeData.GetToolUpgradeCost().ToString() : "-";
        if (upgradeBayCostText != null)
            upgradeBayCostText.text = upgradeData != null ? upgradeData.GetBayUpgradeCost().ToString() : "-";
    }

    public void BuyToolUpgrade()
    {
        int cost = upgradeData.GetToolUpgradeCost();
        if (GameManager.Instance.SpendMoney(cost))
        {
            upgradeData.ApplyToolUpgrade();
            ApplyUpgradeEffectsToGame();
            UpdateAll();
        }
    }

    public void BuyBayUpgrade()
    {
        int cost = upgradeData.GetBayUpgradeCost();
        if (GameManager.Instance.SpendMoney(cost))
        {
            upgradeData.ApplyBayUpgrade();
            ApplyUpgradeEffectsToGame();
            UpdateAll();
        }
    }

    void ApplyUpgradeEffectsToGame()
    {
        if (upgradeData != null && GameManager.Instance != null)
        {
            GameManager.Instance.washEfficiencyMultiplier = upgradeData.GetToolPowerMultiplier();
            GameManager.Instance.rewardMultiplier = upgradeData.GetRewardMultiplier();

            var tool = FindObjectOfType<WashTool3D>();
            if (tool != null) tool.toolPower = upgradeData.GetToolPowerMultiplier();
        }
    }

    void OnCarCleaned()
    {
        GameManager.Instance.AwardForClean();
        // Optionally show popup/UI feedback here
    }

    public void ResetProgress()
    {
        GameManager.Instance.ResetProgress();
        if (upgradeData != null)
        {
            upgradeData.toolLevel = 0;
            upgradeData.bayLevel = 0;
            upgradeData.Save();
        }
        UpdateAll();
    }
}
