

using CpuScheduler.Models;

namespace CpuScheduler.Utilities;

public static class Metrics
{
    public static double AverageWaitingTime(List<Process> processes)
    {
        return processes.Average(p => p.WaitingTime);
    }

    public static double AverageTurnaroundTime(List<Process> processes)
    {
        return processes.Average(p => p.TurnaroundTime);
    }

    public static double CpuUtilization(List<Process> processes)
    {
        if (processes.Count == 0)
            return 0;

        int totalBurst = processes.Sum(p => p.BurstTime);
        int totalTime = processes.Max(p => p.CompletionTime);

        return totalTime == 0 ? 0 : (double)totalBurst / totalTime * 100;
    }

    public static double Throughput(List<Process> processes)
    {
        if (processes.Count == 0)
            return 0;

        int totalTime = processes.Max(p => p.CompletionTime);
        return totalTime == 0 ? 0 : (double)processes.Count / totalTime;
    }
}