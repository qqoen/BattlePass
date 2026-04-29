using UnityEngine;
using System.Collections.Generic;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;
    private const string XPKey = "xp";
    private int _xpUntilNextRank = 45;

    private List<int> _freeClaimedRewards = new();
    private List<int> _preimumClaimedRewards = new();

    void Awake()
    {
        Instance = this;
    }

    public int GetXP()
    {
        var total = GetTotalXP();
        Debug.Log($"total: {total}");
        return total % _xpUntilNextRank;
    }

    private int GetTotalXP()
    {
        if (PlayerPrefs.HasKey(XPKey))
        {
            return PlayerPrefs.GetInt(XPKey);
        }

        return 0;
    }

    public int GetXPUntilNextRank()
    {
        return _xpUntilNextRank;
    }

    public void AddXP(int amount)
    {
        var curXp = GetTotalXP();
        PlayerPrefs.SetInt(XPKey, curXp + amount);
    }

    public int GetRank()
    {
        var curXp = GetTotalXP();
        var curRank = curXp / _xpUntilNextRank;

        return curRank;
    }

    public bool HasPremium()
    {
        if (PlayerPrefs.HasKey("premium"))
        {
            return PlayerPrefs.GetInt("premium") == 1;
        }

        return false;
    }

    public void BuyPremium()
    {
        PlayerPrefs.SetInt("premium", 1);
    }

    public void ClaimFreeReward(int rank)
    {
        _freeClaimedRewards.Add(rank);
    }

    public void ClaimPremiumReward(int rank)
    {
        _preimumClaimedRewards.Add(rank);
    }

    public bool IsFreeRewardClaimed(int rank) => _freeClaimedRewards.Contains(rank);
    public bool IsPremiumRewardClaimed(int rank) => _preimumClaimedRewards.Contains(rank);
}
