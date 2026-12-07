using System;
using System.Globalization;
using TMPro;
using UnityEngine;

public sealed class DailyBonus : MonoBehaviour
{
    private const string SaveKey = "AutoHealth.DailyReward.v1";
    private const string DayFormat = "yyyy-MM-dd";

    [SerializeField] private TextMeshProUGUI _rewardCoin;
    [SerializeField] private UIController _uiController;

    private readonly SeasonalReward _reward = new SeasonalReward();
    private DailyRewardLedger _ledger;

    private void Start()
    {
        _ledger = new DailyRewardLedger(DateTime.MinValue, 0);
        string[] fields = PlayerPrefs.GetString(SaveKey, string.Empty).Split('|');
        if (fields.Length == 2 && DateTime.TryParseExact(fields[0], DayFormat, CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime lastClaimDay) && long.TryParse(fields[1], NumberStyles.None,
                CultureInfo.InvariantCulture, out long balance))
        {
            _ledger = new DailyRewardLedger(lastClaimDay, balance);
        }

        DateTime today = DateTime.Today;
        if (_rewardCoin != null)
            _rewardCoin.text = _reward.CoinsFor(today).ToString(CultureInfo.InvariantCulture);
        if (_ledger.CanClaim(today) && _uiController != null)
            _uiController.ShowDailyBonus();
    }

    public void Claim()
    {
        DateTime today = DateTime.Today;
        if (_ledger != null && _ledger.TryClaim(today, _reward.CoinsFor(today)))
        {
            string day = _ledger.LastClaimDay.ToString(DayFormat, CultureInfo.InvariantCulture);
            PlayerPrefs.SetString(SaveKey, FormattableString.Invariant($"{day}|{_ledger.Balance}"));
            PlayerPrefs.Save();
        }

        if (_uiController != null)
            _uiController.CloseMenu();
    }
}
