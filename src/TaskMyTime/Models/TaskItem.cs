using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics;

namespace TaskMyTime.Models;

public class TaskItem
{
	public int Id { get; set; }
	public string Title { get; set; } = "New Task";
	public string Description { get; set; } = "";
	public Project Project { get; set; }
	[NotMapped]
	public bool IsTimerRunning { get; set; }	
	public TimeSpan ElapsedTime { get; set; }	
	public List<TraceItem> TraceItems { get; set; } = new List<TraceItem>();

}

