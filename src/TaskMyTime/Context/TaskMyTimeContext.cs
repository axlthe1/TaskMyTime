using System.Reflection;
using kDg.FileBaseContext.Extensions;
using Microsoft.EntityFrameworkCore;
using TaskMyTime.Models;

namespace TaskMyTime.Context;

public class TaskMyTimeContext : DbContext
{	
	public DbSet<User> Users { get; set; }
	private static bool cleanExecuted = false;
	public DbSet<TaskItem> Tasks { get; set; }
	public DbSet<Project> Projects { get; set; }

	public DbSet<TraceItem> TraceItems { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{

		optionsBuilder.UseFileBaseContextDatabase("my_local_db");
		base.OnConfiguring(optionsBuilder);


	}

	public async Task DeleteMyDataAsync()
	{
		TraceItems.RemoveRange(await TraceItems.ToListAsync());
		Tasks.RemoveRange(await Tasks.ToListAsync());
		Projects.RemoveRange(await Projects.ToListAsync());
		await SaveChangesAsync();	
    }
}
