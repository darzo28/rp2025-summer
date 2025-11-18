using System.Diagnostics.CodeAnalysis;

namespace ModelLib;

public readonly struct DateTimeInterval : IComparable<DateTimeInterval>
{
    public DateTimeInterval(DateTime start, DateTime end)
    {
        if (end <= start)
        {
            throw new ArgumentException("End must be greater than start", nameof(end));
        }

        Start = start;
        End = end;
    }

    public DateTime Start { get; }

    public DateTime End { get; }

    public TimeSpan Duration => End - Start;

    public static bool operator ==(DateTimeInterval left, DateTimeInterval right) => left.Equals(right);

    public static bool operator !=(DateTimeInterval left, DateTimeInterval right) => !(left == right);

    public static bool operator <(DateTimeInterval left, DateTimeInterval right) => left.CompareTo(right) < 0;

    public static bool operator >(DateTimeInterval left, DateTimeInterval right) => left.CompareTo(right) > 0;

    public static bool operator <=(DateTimeInterval left, DateTimeInterval right) => left.CompareTo(right) <= 0;

    public static bool operator >=(DateTimeInterval left, DateTimeInterval right) => left.CompareTo(right) >= 0;

    public bool Equals(DateTimeInterval other)
    {
        return Start == other.Start && End == other.End;
    }

    public int CompareTo(DateTimeInterval other)
    {
        return Start.CompareTo(other.Start);
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is DateTimeInterval other && Equals(other);
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Start, End);
    }

    public override string ToString()
    {
        return $"{Start:yyyy-MM-dd HH:mm} - {End:yyyy-MM-dd HH:mm}";
    }

    /// <summary>
    ///  Проверяет, пересечение двух интервалов.
    ///  Если интервалы примыкают вплотную друг к другу, это не считается пересечением.
    /// </summary>
    public bool Overlaps(DateTimeInterval other)
    {
        return Start < other.End && other.Start < End;
    }
}