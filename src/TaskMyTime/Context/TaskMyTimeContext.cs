using kDg.FileBaseContext.Extensions;
using Microsoft.EntityFrameworkCore;
using TaskMyTime.Models;

namespace TaskMyTime.Context;

public class TaskMyTimeContext : DbContext
{
	public DbSet<TaskItem> Tasks { get; set; }
	public DbSet<Project> Projects { get; set; }

	public DbSet<TraceItem> TraceItems { get; set; }

	protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
	{
#if DEBUG
		if(File.Exists("my_local_db"))
			// Delete the database file if it exists, for debugging purposes
			// This is not recommended for production use as it will delete all data
			// and should only be used in a development environment.
			File.Delete("my_local_db");
#endif
		optionsBuilder.UseFileBaseContextDatabase("my_local_db");
		base.OnConfiguring(optionsBuilder);
	}
}
