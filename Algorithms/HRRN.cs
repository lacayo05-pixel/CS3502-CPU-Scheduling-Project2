

using CpuScheduler.Models;

namespace CpuScheduler.Algorithms;

public static class HRRN
{
    public static List<Process> Run(List<Process> processes)
    {
        var remaining = processes
            .Select(p => p.Clone())
            .OrderBy(p => p.ArrivalTime)
            .ToList();

        var completed = new List<Process>();
        int currentTime = 0;

        while (remaining.Count > 0)
        {
            var available = remaining
                .Where(p => p.ArrivalTime <= currentTime)
                .ToList();

            if (available.Count == 0)
            {
                currentTime = remaining.Min(p => p.ArrivalTime);
                continue;
            }

            var process = available
                .OrderByDescending(p => (double)(currentTime - p.ArrivalTime + p.BurstTime) / p.BurstTime)
                .First();

            process.WaitingTime = currentTime - process.ArrivalTime;
            currentTime += process.BurstTime;
            process.CompletionTime = currentTime;
            process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;

            remaining.Remove(process);
            completed.Add(process);
        }

        return completed;
    }
}