namespace ModelLib;

public class MeetingSchedule()
{
    private readonly List<DateTimeInterval> intervals = [];
    private readonly Dictionary<string, DateTimeInterval> meetings = [];

    /// <summary>
    ///  Проверяет, занятость переговорной комнаты в указанном интервале.
    /// </summary>
    public bool IsBusy(DateTimeInterval interval)
    {
        int index = intervals.BinarySearch(interval);

        for (int i = Math.Max(0, ~index - 1); i < Math.Min(intervals.Count, ~index + 2); i++)
        {
            if (intervals[i].Overlaps(interval))
            {
                return true;
            }
        }

        return false;
    }

    /// <summary>
    ///  добавляет встречу в указанном интервале.
    /// </summary>
    public void Add(string meetingId, DateTimeInterval interval)
    {
        if (string.IsNullOrEmpty(meetingId))
        {
            throw new ArgumentException("Meeting id cannot be null or empty", nameof(meetingId));
        }

        if (meetings.ContainsKey(meetingId))
        {
            return;
        }

        if (interval.End <= DateTime.Now)
        {
            throw new InvalidOperationException("The meeting has already ended");
        }

        if (IsBusy(interval))
        {
            throw new InvalidOperationException("The interval overlaps with existing meetings");
        }

        meetings.Add(meetingId, interval);

        int index = intervals.BinarySearch(interval);
        if (index < 0)
        {
            intervals.Insert(~index, interval);
        }
        else
        {
            intervals.Insert(index, interval);
        }
    }

    public bool ContainsMeeting(string meetingId)
    {
        return meetings.ContainsKey(meetingId);
    }

    public IEnumerable<KeyValuePair<string, DateTimeInterval>> GetAllMeetings()
    {
        return meetings.OrderBy(m => m.Value);
    }
}