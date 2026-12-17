namespace ShiftLog;

public class Shift
{
    public DateTime Start { get; set; }
    public DateTime End { get; set; }
    //In OnAddClicked, end- start gives a Time Span
    public TimeSpan Length { get; set; }
}