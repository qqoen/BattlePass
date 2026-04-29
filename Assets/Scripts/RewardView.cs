using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[RequireComponent(typeof(RectTransform))]
public class RewardView : MonoBehaviour
{
    [SerializeField] private Image _icon;
    [SerializeField] private TMP_Text _amountText;
    [SerializeField] private RewardIcons _iconsProvider;
    [SerializeField] private GameObject _lockedContainer;
    [SerializeField] private TMP_Text _lockText;
    [SerializeField] private Button _claimButton;
    [SerializeField] private GameObject _claimedContainer;

    public void Initialize(Season.Reward rewardData, int unlockRank, UnityAction onClaim)
    {
        _icon.sprite = _iconsProvider.GetIcon(rewardData.Type);
        _amountText.text = $"x{rewardData.Amount}";
        _lockText.text = $"Unlocked at Rank {unlockRank}";
        _claimButton.onClick.AddListener(() =>
        {
            onClaim();
        });
    }

    public void SetLocked(bool isLocked)
    {
        _lockedContainer.SetActive(isLocked);
    }

    public void SetClaimed()
    {
        _claimedContainer.SetActive(true);
        _claimButton.onClick.RemoveAllListeners();
    }

    public float GetWidth()
    {
        return GetComponent<RectTransform>().sizeDelta.x;
    }
}
