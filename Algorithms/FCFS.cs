using CpuScheduler.Models;

namespace CpuScheduler.Algorithms;

public static class FCFS
{
    public static List<Process> Run(List<Process> processes)
    {
        var result = processes
            .Select(p => p.Clone())
            .OrderBy(p => p.ArrivalTime)
            .ToList();

        int currentTime = 0;

        foreach (var process in result)
        {
            if (currentTime < process.ArrivalTime)
                currentTime = process.ArrivalTime;

            process.WaitingTime = currentTime - process.ArrivalTime;
            currentTime += process.BurstTime;
            process.CompletionTime = currentTime;
            process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
        }

        return result;
    }
}
