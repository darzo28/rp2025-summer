using System.Diagnostics.CodeAnalysis;

namespace ModelLib;

public class MeetingRoom
{
    private readonly MeetingSchedule schedule = new();

    public MeetingRoom(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentException("Room name cannot be null or empty", nameof(name));
        }

        Name = name;
    }

    public string Name { get; }

    public static bool operator ==(MeetingRoom? left, MeetingRoom? right)
    {
        return ReferenceEquals(left, right)
            || (left is not null && right is not null && left.Name == right.Name);
    }

    public static bool operator !=(MeetingRoom? left, MeetingRoom? right) => !(left == right);

    public bool IsBusy(DateTimeInterval interval)
    {
        return schedule.IsBusy(interval);
    }

    public void Add(string meetingId, DateTimeInterval interval)
    {
        schedule.Add(meetingId, interval);
    }

    public bool ContainsMeeting(string meetingId)
    {
        return schedule.ContainsMeeting(meetingId);
    }

    public IEnumerable<KeyValuePair<string, DateTimeInterval>> GetAllMeetings()
    {
        return schedule.GetAllMeetings();
    }

    public override bool Equals([NotNullWhen(true)] object? obj)
    {
        return obj is MeetingRoom other && Name == other.Name;
    }

    public override int GetHashCode()
    {
        return Name.GetHashCode();
    }
}