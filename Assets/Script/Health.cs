using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.Serialization;

public sealed class Health : MonoBehaviour
{
    private const string SaveKey = "AutoHealth.Lives.v1";
    private const int DefaultCapacity = 5;
    private const int DefaultRecoverySeconds = 20;

    [FormerlySerializedAs("maxHealthCount")]
    [SerializeField, Min(1)] private int _maxHealthCount = DefaultCapacity;
    [SerializeField, Min(1)] private int _secondsPerLife = DefaultRecoverySeconds;

    private LifeBank _bank;
    private string _savedState;
    private long _lastUpdatedAt = long.MinValue;

    public int Count => _bank.Count;
    public int Capacity => _bank.Capacity;
    public long SecondsUntilLife => _bank.SecondsUntilLife(_lastUpdatedAt);

    private void Awake()
    {
        _savedState = PlayerPrefs.GetString(SaveKey, string.Empty);
        string[] parts = _savedState.Split('|');
        int count = _maxHealthCount;
        long deadline = 0;
        if (parts.Length == 2 && int.TryParse(parts[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int storedCount)
            && long.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out long storedDeadline))
        {
            count = storedCount;
            deadline = storedDeadline;
        }

        _lastUpdatedAt = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        _bank = new LifeBank(_maxHealthCount, _secondsPerLife, count, deadline, _lastUpdatedAt);
        SaveIfChanged();
    }

    public bool Tick()
    {
        long now = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        if (now == _lastUpdatedAt)
            return false;
        _lastUpdatedAt = now;
        _bank.Advance(now);
        SaveIfChanged();
        return true;
    }

    public void UseLife()
    {
        Tick();
        if (_bank.TrySpend(_lastUpdatedAt))
            SaveIfChanged();
    }

    public void Refill()
    {
        Tick();
        _bank.Refill();
        SaveIfChanged();
    }

    private void SaveIfChanged()
    {
        string state = FormattableString.Invariant($"{_bank.Count}|{_bank.NextLifeAt}");
        if (state == _savedState)
            return;
        _savedState = state;
        PlayerPrefs.SetString(SaveKey, state);
        PlayerPrefs.Save();
    }
}
