namespace ModelLib.Tests;

public class MeetingScheduleTests
{
    [Fact]
    public void Can_check_is_busy_with_empty_schedule()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval = new(GetDateTime(1), GetDateTime(2));

        // Act
        bool result = schedule.IsBusy(interval);

        // Assert
        Assert.False(result);
    }

    [Fact]
    public void Can_check_is_busy_with_nonempty_schedule()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval1 = new(GetDateTime(1), GetDateTime(2));
        DateTimeInterval interval2 = new(GetDateTime(2), GetDateTime(3));

        schedule.Add("meeting1", interval1);

        // Act
        bool result1 = schedule.IsBusy(interval2);
        bool result2 = schedule.IsBusy(interval1);

        // Assert
        Assert.False(result1);
        Assert.True(result2);
    }

    [Fact]
    public void Can_add_interval_with_empty_schedule()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval = new(GetDateTime(1), GetDateTime(2));

        // Act
        schedule.Add("meeting1", interval);

        // Assert
        Assert.True(schedule.ContainsMeeting("meeting1"));
        Assert.True(schedule.IsBusy(interval));
    }

    [Fact]
    public void Cannot_add_overlapping_interval()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval1 = new(GetDateTime(1), GetDateTime(2));
        DateTimeInterval interval2 = new(GetDateTime(1), GetDateTime(4));

        schedule.Add("meeting1", interval1);

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => schedule.Add("meeting2", interval2));
    }

    [Fact]
    public void Can_add_interval_with_nonempty_schedule()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval1 = new(GetDateTime(1), GetDateTime(2));
        DateTimeInterval interval2 = new(GetDateTime(2), GetDateTime(4));

        // Act
        schedule.Add("meeting1", interval1);
        schedule.Add("meeting2", interval2);

        // Assert
        Assert.True(schedule.ContainsMeeting("meeting1"));
        Assert.True(schedule.ContainsMeeting("meeting2"));
    }

    [Fact]
    public void Cannot_add_past_interval()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval pastInterval = new(GetDateTime(-2), GetDateTime(-1));

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => schedule.Add("meeting1", pastInterval));
    }

    [Fact]
    public void Can_add_same_existing_meeting_id()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval = new(GetDateTime(1), GetDateTime(2));

        schedule.Add("meeting1", interval);

        // Act
        schedule.Add("meeting1", interval);

        // Assert
        Assert.True(schedule.ContainsMeeting("meeting1"));
    }

    [Fact]
    public void Can_return_all_meetings_in_order()
    {
        // Arrange
        MeetingSchedule schedule = new();
        DateTimeInterval interval1 = new(GetDateTime(3), GetDateTime(4));
        DateTimeInterval interval2 = new(GetDateTime(1), GetDateTime(2));

        schedule.Add("meeting2", interval1);
        schedule.Add("meeting1", interval2);

        // Act
        List<KeyValuePair<string, DateTimeInterval>> meetings = [.. schedule.GetAllMeetings()];

        // Assert
        Assert.Equal("meeting1", meetings[0].Key);
        Assert.Equal("meeting2", meetings[1].Key);
        Assert.Equal(2, meetings.Count);
    }

    private static DateTime GetDateTime(int addHours = 1)
    {
        return DateTime.Now.AddHours(addHours);
    }
}