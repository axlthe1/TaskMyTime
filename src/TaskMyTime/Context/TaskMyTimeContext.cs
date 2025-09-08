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
#if DEBUG
		var path = Path.Combine(Directory.GetCurrentDirectory(), "artifacts\\bin\\TaskMyTime\\debug\\my_local_db");
		if (Directory.Exists(path) && !cleanExecuted)
		{
			// Delete the database file if it exists, for debugging purposes
			// This is not recommended for production use as it will delete all data
			// and should only be used in a development environment.
			Directory.Delete(path, true);
			cleanExecuted = true;
		}
#endif
		optionsBuilder.UseFileBaseContextDatabase("my_local_db");
		base.OnConfiguring(optionsBuilder);


	}
}
