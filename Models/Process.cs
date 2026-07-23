

namespace CpuScheduler.Models;

public class Process
{
    public int Id { get; set; }
    public int ArrivalTime { get; set; }
    public int BurstTime { get; set; }
    public int Priority { get; set; }
    public int RemainingTime { get; set; }
    public int CompletionTime { get; set; }
    public int WaitingTime { get; set; }
    public int TurnaroundTime { get; set; }

    public Process(int id, int arrivalTime, int burstTime, int priority)
    {
        Id = id;
        ArrivalTime = arrivalTime;
        BurstTime = burstTime;
        Priority = priority;
        RemainingTime = burstTime;
    }

    public Process Clone()
    {
        return new Process(Id, ArrivalTime, BurstTime, Priority);
    }
}