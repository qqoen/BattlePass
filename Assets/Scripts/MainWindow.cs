using UnityEngine;
using UnityEngine.UI;

public class MainWindow : MonoBehaviour
{
    [SerializeField] private Button _battlePassButton;
    [SerializeField] private GameObject _battlePassWindow;

    void Start()
    {
        _battlePassButton.onClick.AddListener(OpenBattlePass);
    }

    void Update()
    {
        
    }

    private void OpenBattlePass()
    {
        _battlePassWindow.SetActive(true);
    }
}
