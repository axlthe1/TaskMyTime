namespace TaskMyTime.Models;

public class Project
{
	public int Id { get; set; }

	public string ProjectExternalCode { get; set; } = "";
	public string Name { get; set; } = "New Project";
	public List<TaskItem> TaskItems { get; set; } = new List<TaskItem>();
}
