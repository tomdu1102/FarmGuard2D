using UnityEngine;
using System;

public class FarmerStats : MonoBehaviour
{
    public static FarmerStats Instance;

    public int level = 1;
    public int exp = 0;
    public int expToNextLevel = 50;
    public int gold = 100;

    public static Action<int> OnLevelUp;

    void Awake()
    {
        if (Instance == null) Instance = this;
    }

    public void AddExp(int amount)
    {
        exp += amount;

        while (exp >= expToNextLevel)
        {
            exp -= expToNextLevel;
            LevelUp();
        }
    }

    void LevelUp()
    {
        level++;
        expToNextLevel += 30;

        int rewardGold = level * 20;
        gold += rewardGold;

        Debug.Log($"LEVEL UP {level} | +{rewardGold} gold");

        OnLevelUp?.Invoke(level);
    }

    public bool SpendGold(int amount)
    {
        if (gold < amount) return false;
        gold -= amount;
        return true;
    }
}
