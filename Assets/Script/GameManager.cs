using System.Globalization;
using UnityEngine;

public sealed class GameManager : MonoBehaviour
{
    private const long SecondsPerMinute = 60;
    private const string FullLabel = "FULL";

    [SerializeField] private UIController _uiController;
    [SerializeField] private Health _health;

    private void Start() => RefreshView();

    private void Update()
    {
        if (_health != null && _health.Tick())
            RefreshView();
    }

    public void OpenMenu()
    {
        if (_health == null || _uiController == null)
            return;
        _health.Tick();
        RefreshView();
        _uiController.SelectMenu(CurrentView());
    }

    public void UseLife()
    {
        if (_health == null)
            return;
        _health.UseLife();
        OpenMenu();
    }

    public void RefillLife()
    {
        if (_health == null)
            return;
        _health.Refill();
        OpenMenu();
    }

    private void RefreshView()
    {
        if (_health == null || _uiController == null)
            return;
        long remaining = _health.SecondsUntilLife;
        string timer = _health.Count == _health.Capacity
            ? FullLabel
            : FormattableStringForTimer(remaining);
        _uiController.UpdateLifeText(_health.Count.ToString(CultureInfo.InvariantCulture), timer);
        if (_uiController.IsLifeMenuOpen)
            _uiController.SelectMenu(CurrentView());
    }

    private string FormattableStringForTimer(long remaining)
    {
        return string.Format(CultureInfo.InvariantCulture, "{0:00}:{1:00}",
            remaining / SecondsPerMinute, remaining % SecondsPerMinute);
    }

    private UIController.ViewLives CurrentView()
    {
        if (_health.Count == 0)
            return UIController.ViewLives.NoLives;
        return _health.Count == _health.Capacity
            ? UIController.ViewLives.Full
            : UIController.ViewLives.NotFull;
    }
}
