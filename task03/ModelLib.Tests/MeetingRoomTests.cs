namespace ModelLib.Tests;

public class MeetingRoomTests
{
    [Fact]
    public void Can_create_room()
    {
        // Act
        MeetingRoom room = new("Test Room");

        // Assert
        Assert.Equal("Test Room", room.Name);
    }

    [Fact]
    public void Cannot_create_room_with_empty_name()
    {
        Assert.Throws<ArgumentException>(() => new MeetingRoom(""));
    }

    [Fact]
    public void Can_add_meeting()
    {
        // Arrange
        MeetingRoom room = new("Test Room");
        DateTimeInterval interval = new(GetDateTime(1), GetDateTime(2));

        // Act
        room.Add("meeting1", interval);

        // Assert
        Assert.True(room.ContainsMeeting("meeting1"));
        Assert.True(room.IsBusy(interval));
    }

    [Fact]
    public void Can_check_is_busy()
    {
        // Arrange
        MeetingRoom room = new MeetingRoom("Test Room");
        DateTimeInterval interval1 = new(GetDateTime(1), GetDateTime(2));
        DateTimeInterval interval2 = new(GetDateTime(2), GetDateTime(3));

        room.Add("meeting1", interval1);

        // Act
        bool result1 = room.IsBusy(interval2);
        bool result2 = room.IsBusy(interval1);

        // Assert
        Assert.False(result1);
        Assert.True(result2);
    }

    [Fact]
    public void Can_return_all_meetings_in_order()
    {
        // Arrange
        MeetingRoom room = new("Test Room");
        DateTimeInterval interval = new(GetDateTime(1), GetDateTime(2));

        room.Add("meeting1", interval);

        // Act
        List<KeyValuePair<string, DateTimeInterval>> meetings = [.. room.GetAllMeetings()];

        // Assert
        Assert.Single(meetings);
        Assert.Equal("meeting1", meetings[0].Key);
    }

    [Fact]
    public void Can_check_equality()
    {
        // Arrange
        MeetingRoom room1 = new("Room 1");
        MeetingRoom room2 = new("Room 1");
        MeetingRoom room3 = new("Room 3");

        // Assert
        Assert.True(room1.Equals(room2));
        Assert.True(room2.Equals(room1));
        Assert.False(room1.Equals(room3));
        Assert.True(room1 == room2);
        Assert.False(room1 == room3);
        Assert.True(room1 != room3);
        Assert.False(room1 != room2);
    }

    [Fact]
    public void Can_return_same_hash_code_for_equal_rooms()
    {
        // Arrange
        MeetingRoom room1 = new("Room 1");
        MeetingRoom room2 = new("Room 1");

        // Act
        int result1 = room1.GetHashCode();
        int result2 = room2.GetHashCode();

        // Assert
        Assert.Equal(result1, result2);
    }

    private static DateTime GetDateTime(int addHours = 1)
    {
        return DateTime.Now.AddHours(addHours);
    }
}
