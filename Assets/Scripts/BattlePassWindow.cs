using BattlePass;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static Season;

public class BattlePassWindow : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Animator _animator;
    [SerializeField] private Season _seasonData;
    [SerializeField] private Button _buyPremiumButton;

    [Header("XPBar")]
    [SerializeField] private TMP_Text _rankText;
    [SerializeField] private Slider _xpBar;
    [SerializeField] private TMP_Text _xpText;

    [Header("Rewards")]
    [SerializeField] private Transform _freeRewardsContainer;
    [SerializeField] private Transform _premiumRewardsContainer;
    [SerializeField] private RewardView _freeRewardPrefab;
    [SerializeField] private RewardView _premiumRewardPrefab;
    [SerializeField] private ScrollRect _rewardsScroll;
    [SerializeField] private RewardsPanelView _rewardsPanelView;

    void Start()
    {
        _closeButton.onClick.AddListener(CloseWindow);
        _buyPremiumButton.onClick.AddListener(OnBuyPremium);

    }

    void Update()
    {
        
    }

    public void Show()
    {
        gameObject.SetActive(true);
        Initialize();
    }

    private void Initialize()
    {
        InitializeXPBar();
        InitializeRewards();
        _buyPremiumButton.gameObject.SetActive(!PlayerData.Instance.HasPremium());
    }

    private void InitializeXPBar()
    {
        var curXp = PlayerData.Instance.GetXP();
        var maxXp = PlayerData.Instance.GetXPUntilNextRank();
        var curRank = PlayerData.Instance.GetRank();

        Debug.Log($"xp: {curXp}, rank: {curRank}");

        _xpText.text = $"{curXp}/{maxXp}";
        _rankText.text = curRank.ToString();
        _xpBar.value = curXp / (float)maxXp;
    }

    private void InitializeRewards()
    {
        _freeRewardsContainer.DestroyChildren();
        _premiumRewardsContainer.DestroyChildren();

        var rewardWidth = 0.0f;
        var curRank = PlayerData.Instance.GetRank();
        var hasPremium = PlayerData.Instance.HasPremium();

        for (var i = 0; i < _seasonData.Days.Count; i++)
        {
            var day = _seasonData.Days[i];

            var freeReward = Instantiate(_freeRewardPrefab, _freeRewardsContainer);
            var premiumReward = Instantiate(_premiumRewardPrefab, _premiumRewardsContainer);

            rewardWidth = freeReward.GetWidth();

            freeReward.Initialize(day.FreeReward, day.UnlockRank, () =>
            {
                freeReward.SetClaimed();
                OnClaimReward(day.FreeReward, day.UnlockRank);
            });
            freeReward.SetLocked(day.UnlockRank > curRank);

            if (PlayerData.Instance.IsFreeRewardClaimed(day.UnlockRank))
            {
                freeReward.SetClaimed();
            }

            premiumReward.Initialize(day.PremiumReward, day.UnlockRank, () =>
            {
                premiumReward.SetClaimed();
                OnClaimPremiumReward(day.PremiumReward, day.UnlockRank);
            });
            premiumReward.SetLocked(day.UnlockRank > curRank || !hasPremium);

            if (PlayerData.Instance.IsPremiumRewardClaimed(day.UnlockRank))
            {
                premiumReward.SetClaimed();
            }
        }

        var baseSize = _rewardsScroll.content.sizeDelta;
        var offset = 30;
        var newWidth = _seasonData.Days.Count * (rewardWidth + offset) + offset;

        _rewardsScroll.content.sizeDelta = new Vector2(newWidth, baseSize.y);
    }

    private void OnClaimReward(Season.Reward reward, int rank)
    {
        var curRank = PlayerData.Instance.GetRank();
        if (rank > curRank)
        {
            return;
        }

        _rewardsPanelView.Show(reward);
        PlayerData.Instance.ClaimFreeReward(rank);
    }

    private void OnClaimPremiumReward(Season.Reward reward, int rank)
    {
        var curRank = PlayerData.Instance.GetRank();
        if (rank > curRank)
        {
            return;
        }

        _rewardsPanelView.Show(reward);
        PlayerData.Instance.ClaimPremiumReward(rank);
    }

    private void OnBuyPremium()
    {
        PlayerData.Instance.BuyPremium();
        _buyPremiumButton.gameObject.SetActive(false);
        InitializeRewards();
    }

    private void CloseWindow()
    {
        _animator.SetTrigger("Close");
    }

    public void OnClosed()
    {
        gameObject.SetActive(false);
    }
}
