using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using TaskMyTime.Context;
using TaskMyTime.Interfaces;
using TaskMyTime.Models;

namespace TaskMyTime.Services;

public class TaskService : ITaskService
{

	private const int SECONDSDELAY = 1;
	private static Timer timer;
	public static object Lock = new object();

	public static TaskItem CurrentRunningTask { get; set; }
	public static TimeSpan CurrentTimeSpan { get; set; }

	public static Func<TimeSpan, Task> CurrentUpdateStatusCallback { get; set; }

	private readonly TaskMyTimeContext _dbContext;

	public TaskService(TaskMyTimeContext dbContext)
	{
		_dbContext = dbContext;
	}
	public async Task<List<TaskItem>> GetTasks(Project project)
	{
		return await _dbContext.Tasks.Include(t => t.Project)
				.Where(t => t.Project.Id == project.Id).ToListAsync();

	}

	public async Task AddTask(TaskItem task)
	{
		_dbContext.Tasks.Add(task);
		_dbContext.Update(task.Project);
		await _dbContext.SaveChangesAsync();
	}

	public async Task SaveTaskAsync(TaskItem task)
	{
		_dbContext.Tasks.Update(task);
		await _dbContext.SaveChangesAsync();
	}

	public TimeSpan AddTaskTraceItem(TaskItem task, TimeSpan elapsedTime)
	{
		TraceItem traceItem = new TraceItem
		{
			CurrentTask = task,
			ElapsedTime = elapsedTime,
			InsertDate = DateTime.Now
		};
		task.TraceItems.Add(traceItem);
		_dbContext.TraceItems.Add(traceItem);
		TimeSpan totalElapsedTime = RecalculateTaskElapsedTime(task);
		_dbContext.SaveChanges();
		return totalElapsedTime;

	}

	public TimeSpan RecalculateTaskElapsedTime(TaskItem task)
	{
		TimeSpan totalElapsedTime = new TimeSpan();
		task.TraceItems.ForEach(t => totalElapsedTime.Add(t.ElapsedTime));
		task.ElapsedTime = totalElapsedTime;
		return totalElapsedTime;
	}

	public TimeSpan UpdateTaskElapsedTime(TaskItem task, TimeSpan elapsedTime, bool inserTrace = false)
	{


		DateTime actualEndDate = DateTime.Now;





		if (inserTrace)
		{
			if (task.TraceItems == null)
				task.TraceItems = new List<TraceItem>();

			task.TraceItems.Add(new TraceItem
			{
				CurrentTask = task,
				ElapsedTime = elapsedTime,
				InsertDate = DateTime.Now
			});

		}

		task.ElapsedTime.Add(elapsedTime);
		task.ElapsedTime = elapsedTime;
		_dbContext.SaveChanges();

		return task.ElapsedTime;

	}

	public async Task StartTimer(TaskItem task, TimeSpan span, Func<TimeSpan, Task> updateStatusCallback = null)
	{


		if (CurrentRunningTask != null && CurrentRunningTask.Id != task.Id)
		{
			await StopTimer(CurrentRunningTask, CurrentTimeSpan);
		}
		CurrentTimeSpan = span;
		CurrentRunningTask = task;
		CurrentUpdateStatusCallback = updateStatusCallback;
		task.IsTimerRunning = true;


		timer = new Timer(async (object? context) =>
		{
			if (CurrentRunningTask != null && CurrentRunningTask.IsTimerRunning)
			{
				CurrentTimeSpan = CurrentTimeSpan.Add(TimeSpan.FromSeconds(SECONDSDELAY));
				span = CurrentTimeSpan;
				if (updateStatusCallback != null)
					await updateStatusCallback(span);
			}
		}, null, TimeSpan.FromSeconds(SECONDSDELAY), TimeSpan.FromSeconds(SECONDSDELAY));


	}

	private void UpdateCurrentStartedTask(object? context)
	{

	}

	public async Task StopTimer(TaskItem task, TimeSpan elapsedTime)
	{
		if (CurrentRunningTask != null && CurrentRunningTask.Id == task.Id)
		{
			UpdateTaskElapsedTime(task, elapsedTime, true);
			task.IsTimerRunning = false;
			CurrentRunningTask = null; // Clear the current running task			
			if (timer != null)
			{
				timer.Dispose();
				timer = null;
			}
			if (CurrentUpdateStatusCallback != null)
				await CurrentUpdateStatusCallback(CurrentTimeSpan);

		}
	}

	public async Task RemoveTask(Project project, TaskItem task)
	{
		var t = _dbContext.Tasks.FirstOrDefault(p => p.Id == task.Id);
		_dbContext.Tasks.Remove(t);

		project.TaskItems.Remove(task);

		await _dbContext.SaveChangesAsync();
	}
}
