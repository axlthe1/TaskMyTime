using TaskMyTime.Models;

namespace TaskMyTime.Interfaces;

public interface ITaskService
{
	/// <summary>
	/// Get list of all tasks for specific project
	/// </summary>
	/// <param name="project"></param>
	/// <returns></returns>
	Task<List<TaskItem>> GetTasks(Project project);
	/// <summary>
	/// Add new Task for project
	/// </summary>
	/// <param name="task"></param>
	/// <returns></returns> 
	Task AddTask(TaskItem task);
	/// <summary>
	/// Saves current Task
	/// </summary>
	/// <param name="task"></param>
	/// <returns></returns>
	Task SaveTaskAsync(TaskItem task);
	/// <summary>
	/// Adds a trace item to task and updates the elapsed time.
	/// </summary>
	/// <param name="task"></param>
	/// <param name="elapsedTime"></param>
	/// <returns></returns>
	TimeSpan AddTaskTraceItem(TaskItem task, TimeSpan elapsedTime);
	/// <summary>
	/// recalculates total elapsed time for task
	/// </summary>
	/// <param name="task"></param>
	/// <returns></returns>
	TimeSpan RecalculateTaskElapsedTime(TaskItem task);
	/// <summary>
	/// Updates the elapsed time for a task based on start and optional end date.
	/// </summary>
	/// <param name="task"></param>
	/// <param name="startDate"></param>
	/// <param name="endDate"></param>
	/// <param name="inserTrace"></param>
	/// <returns></returns>
	TimeSpan UpdateTaskElapsedTime(TaskItem task, TimeSpan elapsedTime, bool inserTrace = false);

	Task StartTimer(TaskItem task, TimeSpan span, Func<TimeSpan, Task> updateStatusCallback = null);
	Task StopTimer(TaskItem task, TimeSpan span);
	Task RemoveTask(Project project, TaskItem task);
}
