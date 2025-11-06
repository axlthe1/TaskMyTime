using TaskMyTime.Models;

public class TraceItem
{
    public int Id { get; set; }
    public required TaskItem CurrentTask { get; set; }

    public required TimeSpan ElapsedTime { get; set; }
    public required DateTime InsertDate { get; set; }

    public bool Managed { get; set; }

}