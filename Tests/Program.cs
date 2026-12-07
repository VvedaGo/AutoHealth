using System;

internal sealed class Program
{
    private int _passed;

    private static void Main() => new Program().Run();

    private void Run()
    {
        Case("spend never drops below zero", () =>
        {
            LifeBank bank = new LifeBank(2, 20, 2, 0, 100);
            Check(bank.TrySpend(100) && bank.TrySpend(101) && !bank.TrySpend(102));
            Check(bank.Count == 0 && bank.SecondsUntilLife(102) == 18);
        });
        Case("spending does not restart recovery", () =>
        {
            LifeBank bank = new LifeBank(5, 20, 5, 0, 100);
            bank.TrySpend(100);
            bank.TrySpend(109);
            bank.Advance(120);
            Check(bank.Count == 4 && bank.NextLifeAt == 140);
        });
        Case("offline recovery catches up without exceeding capacity", () =>
        {
            LifeBank bank = new LifeBank(5, 20, 1, 120, 161);
            Check(bank.Count == 4 && bank.NextLifeAt == 180);
            bank.Advance(1000);
            Check(bank.Count == 5 && bank.NextLifeAt == 0);
        });
        Case("manual refill clears the recovery deadline", () =>
        {
            LifeBank bank = new LifeBank(3, 20, 1, 120, 100);
            bank.Refill();
            bank.Refill();
            Check(bank.Count == 3 && bank.NextLifeAt == 0 && bank.SecondsUntilLife(100) == 0);
        });
        Case("backward clock does not create a long recovery lockout", () =>
        {
            LifeBank bank = new LifeBank(3, 20, 1, 120, 100);
            bank.Advance(50);
            Check(bank.Count == 1 && bank.NextLifeAt == 70);
        });
        Case("seasons reset on March, June, September and December", () =>
        {
            SeasonalReward reward = new SeasonalReward();
            foreach (int month in new[] { 3, 6, 9, 12 })
                Check(reward.CoinsFor(new DateTime(2024, month, 1)) == 2);
        });
        Case("winter counts through a leap year", () =>
        {
            SeasonalReward reward = new SeasonalReward();
            Check(reward.DayInSeason(new DateTime(2024, 1, 1)) == 32);
            Check(reward.DayInSeason(new DateTime(2024, 2, 29)) == 91);
            Check(reward.DayInSeason(new DateTime(2025, 2, 28)) == 90);
        });
        Case("reward recurrence includes the third day", () =>
        {
            SeasonalReward reward = new SeasonalReward();
            Check(reward.CoinsFor(new DateTime(2024, 3, 1)) == 2);
            Check(reward.CoinsFor(new DateTime(2024, 3, 2)) == 3);
            Check(reward.CoinsFor(new DateTime(2024, 3, 3)) == 4);
            Check(reward.CoinsFor(new DateTime(2024, 3, 4)) == 5);
        });
        Case("same-date and earlier claims do not increase saved balance", () =>
        {
            DateTime today = new DateTime(2024, 3, 1, 18, 0, 0);
            DailyRewardLedger ledger = new DailyRewardLedger(DateTime.MinValue, 0);
            Check(ledger.TryClaim(today, 2) && !ledger.TryClaim(today.AddHours(-3), 2));
            DailyRewardLedger restored = new DailyRewardLedger(ledger.LastClaimDay, ledger.Balance);
            Check(!restored.TryClaim(today.AddDays(-1), 2));
            Check(restored.TryClaim(today.AddDays(1), 3) && restored.Balance == 5);
        });
        Console.WriteLine($"{_passed} logic tests passed.");
    }

    private void Case(string name, Action act)
    {
        act();
        _passed++;
        Console.WriteLine($"PASS {name}");
    }

    private void Check(bool condition)
    {
        if (!condition)
            throw new InvalidOperationException("Assertion failed.");
    }
}
