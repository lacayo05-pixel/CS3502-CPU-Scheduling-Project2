using CpuScheduler.Models;

namespace CpuScheduler.Algorithms;

public static class PriorityScheduler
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
                .OrderBy(p => p.Priority)
                .ThenBy(p => p.ArrivalTime)
                .ThenBy(p => p.Id)
                .ToList();

            if (available.Count == 0)
            {
                currentTime = remaining.Min(p => p.ArrivalTime);
                continue;
            }

            var process = available.First();
            remaining.Remove(process);

            process.WaitingTime = currentTime - process.ArrivalTime;
            currentTime += process.BurstTime;
            process.CompletionTime = currentTime;
            process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;

            completed.Add(process);
        }

        return completed;
    }
}