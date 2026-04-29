using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "Season", menuName = "Scriptable Objects/Battle Pass/Season")]
public class Season : ScriptableObject
{
    public List<Day> Days;

    [Serializable]
    public class Day
    {
        public Reward FreeReward;
        public Reward PremiumReward;
        public int UnlockRank;
    }

    [Serializable]
    public class Reward
    {
        public RewardType Type;
        public int Amount;
    }

    public enum RewardType
    {
        None = 0,
        Gold = 1,
        Gems = 2,
    }
}
