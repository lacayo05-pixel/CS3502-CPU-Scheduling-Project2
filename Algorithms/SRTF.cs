using CpuScheduler.Models;

namespace CpuScheduler.Algorithms;

public static class SRTF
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
                .OrderBy(p => p.RemainingTime)
                .ThenBy(p => p.ArrivalTime)
                .ToList();

            if (available.Count == 0)
            {
                currentTime = remaining.Min(p => p.ArrivalTime);
                continue;
            }

            var process = available.First();
            process.RemainingTime--;
            currentTime++;

            if (process.RemainingTime == 0)
            {
                process.CompletionTime = currentTime;
                process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
                process.WaitingTime = process.TurnaroundTime - process.BurstTime;
                remaining.Remove(process);
                completed.Add(process);
            }
        }

        return completed;
    }
}
