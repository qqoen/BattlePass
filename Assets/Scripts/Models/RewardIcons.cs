using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "RewardIcons", menuName = "Scriptable Objects/RewardIcons")]
public class RewardIcons : ScriptableObject
{
    public List<RewardIconEntry> Icons;
    public Sprite DefaultIcon;

    [System.Serializable]
    public class RewardIconEntry
    {
        public Season.RewardType RewardType;
        public Sprite Icon;
    }

    public Sprite GetIcon(Season.RewardType rewardType)
    {
        for (int i = 0; i < Icons.Count; i++)
        {
            if (Icons[i].RewardType == rewardType)
            {
                return Icons[i].Icon;
            }
        }

        return DefaultIcon;
    }
}
