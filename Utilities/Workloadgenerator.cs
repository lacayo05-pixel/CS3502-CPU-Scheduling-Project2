using CpuScheduler.Models;

namespace CpuScheduler.Utilities;

public static class WorkloadGenerator
{
    private static readonly Random random = new();

    public static List<Process> Generate(int count)
    {
        var processes = new List<Process>();

        for (int i = 1; i <= count; i++)
        {
            processes.Add(new Process(
                id: i,
                arrivalTime: random.Next(0, 10),
                burstTime: random.Next(1, 10),
                priority: random.Next(1, 6)
            ));
        }

        return processes;
    }

    public static List<Process> GenerateSmall()
    {
        return Generate(10);
    }

    public static List<Process> GenerateMedium()
    {
        return Generate(50);
    }

    public static List<Process> GenerateLarge()
    {
        return Generate(100);
    }
}