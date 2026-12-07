using System;

public sealed class SeasonalReward
{
    private const long FirstReward = 2;
    private const long SecondReward = 3;
    private const decimal PreviousDayWeight = 0.6m;

    public int DayInSeason(DateTime date)
    {
        int year = date.Year;
        int month;
        if (date.Month <= 2)
        {
            if (year == 1)
                return date.DayOfYear;
            year--;
            month = 12;
        }
        else
        {
            month = date.Month / 3 * 3;
        }

        return (date.Date - new DateTime(year, month, 1)).Days + 1;
    }

    public long CoinsFor(DateTime date)
    {
        int day = DayInSeason(date);
        if (day == 1)
            return FirstReward;

        long previous = FirstReward;
        long current = SecondReward;
        for (int i = 3; i <= day; i++)
        {
            long next = (long)Math.Round(current * PreviousDayWeight + previous, MidpointRounding.AwayFromZero);
            previous = current;
            current = next;
        }

        return current;
    }
}
