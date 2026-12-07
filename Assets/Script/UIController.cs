using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class UIController : MonoBehaviour
{
    private const float TransitionSeconds = 0.25f;
    private const float OpenBackdropAlpha = 0.5f;

    public enum ViewLives { Full, NotFull, NoLives }

    [SerializeField] private GameObject _fullLives;
    [SerializeField] private GameObject _notFullLives;
    [SerializeField] private GameObject _noLives;
    [SerializeField] private GameObject _dailyBonus;
    [SerializeField] private TextMeshProUGUI[] _timerHealth;
    [SerializeField] private TextMeshProUGUI[] _countHealth;
    [SerializeField] private RectTransform _openPosition;
    [SerializeField] private RectTransform _closePosition;
    [SerializeField] private Image _backGround;

    private GameObject _currentMenu;
    private Sequence _transition;

    public bool IsLifeMenuOpen => _currentMenu != null && _currentMenu != _dailyBonus;

    private void Awake()
    {
        HidePanel(_fullLives);
        HidePanel(_notFullLives);
        HidePanel(_noLives);
        HidePanel(_dailyBonus);
        if (_backGround != null)
        {
            SetBackdropAlpha(0);
            _backGround.gameObject.SetActive(false);
        }
    }

    private void OnDisable() => StopTransition();

    public void SelectMenu(ViewLives selectedView)
    {
        switch (selectedView)
        {
            case ViewLives.Full: ShowMenu(_fullLives); break;
            case ViewLives.NotFull: ShowMenu(_notFullLives); break;
            case ViewLives.NoLives: ShowMenu(_noLives); break;
        }
    }

    public void ShowDailyBonus() => ShowMenu(_dailyBonus);

    public void CloseMenu()
    {
        if (_currentMenu == null)
            return;

        StopTransition();
        GameObject closing = _currentMenu;
        _currentMenu = null;
        _transition = DOTween.Sequence().SetUpdate(true);
        if (_closePosition != null)
            _transition.Join(closing.transform.DOMove(_closePosition.position, TransitionSeconds));
        FadeBackdrop(0);
        _transition.OnComplete(() =>
        {
            _transition = null;
            HidePanel(closing);
            if (_backGround != null)
                _backGround.gameObject.SetActive(false);
        });
    }

    public void UpdateLifeText(string count, string remaining)
    {
        SetText(_countHealth, count);
        SetText(_timerHealth, remaining);
    }

    private void ShowMenu(GameObject panel)
    {
        if (panel == null || panel == _currentMenu)
            return;

        StopTransition();
        HidePanel(_fullLives);
        HidePanel(_notFullLives);
        HidePanel(_noLives);
        HidePanel(_dailyBonus);
        _currentMenu = panel;
        panel.SetActive(true);
        if (_backGround != null)
            _backGround.gameObject.SetActive(true);

        _transition = DOTween.Sequence().SetUpdate(true);
        if (_openPosition != null)
            _transition.Join(panel.transform.DOMove(_openPosition.position, TransitionSeconds));
        FadeBackdrop(OpenBackdropAlpha);
        _transition.OnComplete(() => _transition = null);
    }

    private void FadeBackdrop(float alpha)
    {
        if (_backGround != null)
            _transition.Join(DOTween.To(() => _backGround.color.a, SetBackdropAlpha, alpha, TransitionSeconds));
    }

    private void SetBackdropAlpha(float alpha)
    {
        Color color = _backGround.color;
        color.a = alpha;
        _backGround.color = color;
    }

    private void HidePanel(GameObject panel)
    {
        if (panel == null)
            return;

        if (_closePosition != null)
            panel.transform.position = _closePosition.position;
        // Keep DailyBonus active so its Start can load the claim state.
        if (panel != _dailyBonus)
            panel.SetActive(false);
    }

    private void StopTransition()
    {
        if (_transition != null)
            _transition.Kill();
        _transition = null;
    }

    private void SetText(TextMeshProUGUI[] labels, string value)
    {
        if (labels == null)
            return;
        foreach (TextMeshProUGUI label in labels)
        {
            if (label != null && label.text != value)
                label.text = value;
        }
    }
}
