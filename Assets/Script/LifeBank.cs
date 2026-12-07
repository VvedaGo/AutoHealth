using System;

public sealed class LifeBank
{
    private readonly int _secondsPerLife;

    public LifeBank(int capacity, int secondsPerLife, int count, long nextLifeAt, long now)
    {
        Capacity = Math.Max(1, capacity);
        _secondsPerLife = Math.Max(1, secondsPerLife);
        Count = Math.Max(0, Math.Min(count, Capacity));
        NextLifeAt = Count == Capacity ? 0 : nextLifeAt > 0 ? nextLifeAt : now + _secondsPerLife;
        Advance(now);
    }

    public int Capacity { get; }
    public int Count { get; private set; }
    public long NextLifeAt { get; private set; }

    public void Advance(long now)
    {
        if (Count == Capacity)
            return;

        if (NextLifeAt > now + _secondsPerLife)
            NextLifeAt = now + _secondsPerLife;
        if (now < NextLifeAt)
            return;

        long recovered = Math.Min(Capacity - Count, 1 + (now - NextLifeAt) / _secondsPerLife);
        Count += (int)recovered;
        NextLifeAt = Count == Capacity ? 0 : NextLifeAt + recovered * _secondsPerLife;
    }

    public bool TrySpend(long now)
    {
        Advance(now);
        if (Count == 0)
            return false;

        if (Count == Capacity)
            NextLifeAt = now + _secondsPerLife;
        Count--;
        return true;
    }

    public void Refill()
    {
        Count = Capacity;
        NextLifeAt = 0;
    }

    public long SecondsUntilLife(long now) => Math.Max(0, NextLifeAt - now);
}
