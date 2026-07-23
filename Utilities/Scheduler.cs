

using CpuScheduler.Models;
using CpuScheduler.Algorithms;

namespace CpuScheduler.Utilities;

public static class Scheduler
{
    public static List<Process> Run(string algorithm, List<Process> processes)
    {
        return algorithm.Trim().ToUpperInvariant() switch
        {
            "FCFS" => FCFS.Run(processes),
            "SJF" => SJF.Run(processes),
            "ROUNDROBIN" => RoundRobin.Run(processes),
            "ROUND ROBIN" => RoundRobin.Run(processes),
            "PRIORITY" => PriorityScheduler.Run(processes),
            "SRTF" => SRTF.Run(processes),
            "HRRN" => HRRN.Run(processes),
            _ => throw new ArgumentException($"Unknown scheduling algorithm: {algorithm}")
        };
    }
}