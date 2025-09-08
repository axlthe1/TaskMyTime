using TaskMyTime.Models;

namespace TaskMyTime.Interfaces;

public interface ITraceService
{
        List<TraceItem> GetMonthTrace(int month, int year);
}