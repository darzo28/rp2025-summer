using System;
using System.Drawing;

namespace ModelLib.Tests;

public class DateTimeIntervalTests
{
    [Fact]
    public void Can_create_interval_with_valid_properties()
    {
        DateTime start = new(2025, 11, 1, 15, 0, 0);
        DateTime end = new(2025, 11, 1, 15, 30, 0);

        DateTimeInterval interval = new(start, end);

        Assert.Equal(start, interval.Start);
        Assert.Equal(end, interval.End);
        Assert.Equal(TimeSpan.FromMinutes(30), interval.Duration);
    }

    [Theory]
    [MemberData(nameof(ConstructorNotSuccessTestData))]
    public void Cannot_create_interval_with_end_less_or_equal_start(DateTime start, DateTime end)
    {
        Assert.Throws<ArgumentException>(() => new DateTimeInterval(start, end));
    }

    public static TheoryData<DateTime, DateTime> ConstructorNotSuccessTestData()
    {
        DateTime dateTime = new(2025, 11, 1, 15, 0, 0);

        return new TheoryData<DateTime, DateTime>
        {
            { dateTime, dateTime },
            { dateTime.AddHours(1), dateTime },
        };
    }

    [Theory]
    [MemberData(nameof(EqualityTestData))]
    public void Can_check_equality(DateTimeInterval interval1, DateTimeInterval interval2, bool expected)
    {
        Assert.Equal(expected, interval1.Equals(interval2));
        Assert.Equal(expected, interval2.Equals(interval1));
        Assert.Equal(expected, interval1 == interval2);
        Assert.Equal(!expected, interval1 != interval2);
    }

    public static TheoryData<DateTimeInterval, DateTimeInterval, bool> EqualityTestData()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval1 = new(dateTime, dateTime.AddHours(1));
        DateTimeInterval interval2 = new(dateTime.AddHours(1), dateTime.AddHours(2));

        return new TheoryData<DateTimeInterval, DateTimeInterval, bool>
        {
            { interval1, interval1, true },
            { interval1, interval2, false },
        };
    }

    [Theory]
    [MemberData(nameof(EqualityObjectTestData))]
    public void Can_check_equality_with_object(object? obj, bool expected)
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval = new(dateTime.AddHours(1), dateTime.AddHours(2));
        Assert.Equal(expected, interval.Equals(obj));
    }

    public static TheoryData<object?, bool> EqualityObjectTestData()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval = new(dateTime.AddHours(1), dateTime.AddHours(2));

        return new TheoryData<object?, bool>
        {
            { null, false },
            { 'c', false },
            { "string", false },
            { 1, false },
            { 1.1, false },
            { true, false },
            { dateTime, false },
            { (object)interval, true },
        };
    }

    [Theory]
    [MemberData(nameof(CompareToTestData))]
    public void CompareTo_ShouldReturnCorrectResult(DateTimeInterval a, DateTimeInterval b, int expected)
    {
        int result = a.CompareTo(b);

        Assert.Equal(expected, result);
    }

    [Theory]
    [MemberData(nameof(CompareToTestData))]
    public void Can_check_comparability(DateTimeInterval interval1, DateTimeInterval interval2, int expected)
    {
        Assert.Equal(expected <= 0, interval1 <= interval2);
        Assert.Equal(expected < 0, interval1 < interval2);
        Assert.Equal(expected >= 0, interval1 >= interval2);
        Assert.Equal(expected > 0, interval1 > interval2);
    }

    public static TheoryData<DateTimeInterval, DateTimeInterval, int> CompareToTestData()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval1 = new(dateTime, dateTime.AddHours(1));
        DateTimeInterval interval2 = new(dateTime.AddHours(1), dateTime.AddHours(2));

        return new TheoryData<DateTimeInterval, DateTimeInterval, int>
        {
            { interval1, interval2, -1 },
            { interval1, interval1, 0 },
            { interval2, interval1, 1 },
        };
    }

    [Fact]
    public void Can_return_same_hash_code_for_equal_intervals()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval1 = new(dateTime, dateTime.AddHours(1));
        DateTimeInterval interval2 = new(dateTime, dateTime.AddHours(1));

        Assert.Equal(interval1.GetHashCode(), interval2.GetHashCode());
    }

    [Fact]
    public void Can_return_string_format()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval = new(dateTime.AddHours(1), dateTime.AddHours(2));

        string result = interval.ToString();

        Assert.Equal("2025-11-01 13:00 - 2025-11-01 14:00", result);
    }

    [Theory]
    [MemberData(nameof(OverlapsTestData))]
    public void Overlaps_ShouldReturnCorrectResult(DateTimeInterval a, DateTimeInterval b, bool expected)
    {
        bool result = a.Overlaps(b);

        Assert.Equal(expected, result);
    }

    public static TheoryData<DateTimeInterval, DateTimeInterval, bool> OverlapsTestData()
    {
        DateTime dateTime = new(2025, 11, 1, 12, 0, 0);
        DateTimeInterval interval1 = new(dateTime, dateTime.AddHours(1));
        DateTimeInterval interval2 = new(dateTime, dateTime.AddHours(2));
        DateTimeInterval interval3 = new(dateTime, dateTime.AddHours(3));
        DateTimeInterval interval4 = new(dateTime.AddHours(1), dateTime.AddHours(2));
        DateTimeInterval interval5 = new(dateTime.AddHours(1), dateTime.AddHours(3));
        DateTimeInterval interval6 = new(dateTime.AddHours(2), dateTime.AddHours(3));

        return new TheoryData<DateTimeInterval, DateTimeInterval, bool>
        {
            { interval1, interval1, true },
            { interval1, interval2, true },
            { interval3, interval4, true },
            { interval2, interval5, true },
            { interval1, interval4, false },
            { interval1, interval6, false },
        };
    }


}
