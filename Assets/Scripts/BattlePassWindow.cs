using UnityEngine;
using UnityEngine.UI;

public class BattlePassWindow : MonoBehaviour
{
    [SerializeField] private Button _closeButton;
    [SerializeField] private Animator _animator;

    void Start()
    {
        _closeButton.onClick.AddListener(CloseWindow);
    }

    void Update()
    {
        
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
