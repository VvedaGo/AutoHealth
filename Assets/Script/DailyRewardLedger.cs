using System;

public sealed class DailyRewardLedger
{
    public DailyRewardLedger(DateTime lastClaimDay, long balance)
    {
        LastClaimDay = lastClaimDay.Date;
        Balance = Math.Max(0, balance);
    }

    public DateTime LastClaimDay { get; private set; }
    public long Balance { get; private set; }

    public bool CanClaim(DateTime today) => today.Date > LastClaimDay;

    public bool TryClaim(DateTime today, long amount)
    {
        if (amount <= 0 || !CanClaim(today))
            return false;

        Balance += Math.Min(amount, long.MaxValue - Balance);
        LastClaimDay = today.Date;
        return true;
    }
}
