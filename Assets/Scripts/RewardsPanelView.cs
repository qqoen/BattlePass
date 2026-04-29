using BattlePass;
using UnityEngine;
using UnityEngine.UI;

public class RewardsPanelView : MonoBehaviour
{
    [SerializeField] private Transform _rewardsContainer;
    [SerializeField] private RewardView _rewardPrefab;
    [SerializeField] private Button _closeButton;

    void Start()
    {
        _closeButton.onClick.AddListener(OnClose);
    }

    public void Show(Season.Reward reward)
    {
        _rewardsContainer.DestroyChildren();

        gameObject.SetActive(true);

        var rewardView = Instantiate(_rewardPrefab, _rewardsContainer);

        rewardView.Initialize(reward, 0, () =>
        {

        });
    }

    private void OnClose()
    {
        gameObject.SetActive(false);
    }
}
