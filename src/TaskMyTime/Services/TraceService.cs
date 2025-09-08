using Microsoft.AspNetCore.Components;
using Microsoft.EntityFrameworkCore;
using TaskMyTime.Context;
using TaskMyTime.Interfaces;
using TaskMyTime.Models;

namespace TaskMyTime.Services;

public class TraceService : ITraceService
{
    private TaskMyTimeContext _dbContext;

    public List<TraceItem> GetMonthTrace(int month, int year)
    {
        return _dbContext.TraceItems
        .Include(p => p.CurrentTask)
        .Include(p => p.CurrentTask.Project)
        .Where(p => p.InsertDate >= new DateTime(year, month, 1)
        && p.InsertDate <= new DateTime(year, month, DateTime.DaysInMonth(year, month))
        ).ToList();
    }

    public TraceService(TaskMyTimeContext dbContext)
    {
        _dbContext = dbContext;
    }

}