using UnityEngine;
using UnityEngine.UI;

public class MainWindow : MonoBehaviour
{
    [SerializeField] private Button _battlePassButton;
    [SerializeField] private Button _getXPButton;
    [SerializeField] private Button _clearPrefsButton;
    [SerializeField] private BattlePassWindow _battlePassWindow;

    void Start()
    {
        _battlePassButton.onClick.AddListener(OpenBattlePass);
        _getXPButton.onClick.AddListener(OnGetXP);
        _clearPrefsButton.onClick.AddListener(OnClearPrefs);
    }

    void Update()
    {
        
    }

    private void OpenBattlePass()
    {
        _battlePassWindow.Show();
    }

    private void OnGetXP()
    {
        PlayerData.Instance.AddXP(10);
    }

    private void OnClearPrefs()
    {
        PlayerPrefs.DeleteAll();
    }
}
