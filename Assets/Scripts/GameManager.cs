using UnityEngine;
using UnityEngine.SceneManagement;
using System;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Game Money")]
    public int money = 0;
    public int baseWashReward = 50;

    [Header("Multipliers / Upgrades")]
    public float washEfficiencyMultiplier = 1f;
    public float rewardMultiplier = 1f;

    public event Action<int> OnMoneyChanged;
    public event Action OnSaveLoaded;

    const string MONEY_KEY = "CW_MONEY";
    const string EFF_KEY = "CW_EFF";
    const string REW_KEY = "CW_REW";

    void Awake()
    {
        if (Instance == null) { Instance = this; DontDestroyOnLoad(gameObject); }
        else Destroy(gameObject);
    }

    void Start()
    {
        LoadProgress();
    }

    public void AddMoney(int amount)
    {
        money += amount;
        OnMoneyChanged?.Invoke(money);
        SaveProgress();
    }

    public bool SpendMoney(int amount)
    {
        if (money >= amount)
        {
            money -= amount;
            OnMoneyChanged?.Invoke(money);
            SaveProgress();
            return true;
        }
        return false;
    }

    public void SaveProgress()
    {
        PlayerPrefs.SetInt(MONEY_KEY, money);
        PlayerPrefs.SetFloat(EFF_KEY, washEfficiencyMultiplier);
        PlayerPrefs.SetFloat(REW_KEY, rewardMultiplier);
        PlayerPrefs.Save();
    }

    public void LoadProgress()
    {
        money = PlayerPrefs.GetInt(MONEY_KEY, money);
        washEfficiencyMultiplier = PlayerPrefs.GetFloat(EFF_KEY, washEfficiencyMultiplier);
        rewardMultiplier = PlayerPrefs.GetFloat(REW_KEY, rewardMultiplier);
        OnMoneyChanged?.Invoke(money);
        OnSaveLoaded?.Invoke();
    }

    public void ResetProgress()
    {
        PlayerPrefs.DeleteKey(MONEY_KEY);
        PlayerPrefs.DeleteKey(EFF_KEY);
        PlayerPrefs.DeleteKey(REW_KEY);
        LoadProgress();
    }

    public void AwardForClean()
    {
        int reward = Mathf.RoundToInt(baseWashReward * rewardMultiplier);
        AddMoney(reward);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }
}
