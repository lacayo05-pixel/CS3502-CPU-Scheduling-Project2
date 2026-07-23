using CpuScheduler.Utilities;

Console.WriteLine("====================================");
Console.WriteLine("      CPU Scheduling Simulator");
Console.WriteLine("====================================");

string[] algorithms =
{
    "FCFS",
    "SJF",
    "RoundRobin",
    "Priority",
    "SRTF",
    "HRRN"
};

var workload = WorkloadGenerator.GenerateLarge();

foreach (string algorithm in algorithms)
{
    var results = Scheduler.Run(algorithm, workload);

    Console.WriteLine($"\n--- {algorithm} ---");
    Console.WriteLine($"Average Waiting Time: {Metrics.AverageWaitingTime(results):F2}");
    Console.WriteLine($"Average Turnaround Time: {Metrics.AverageTurnaroundTime(results):F2}");
    Console.WriteLine($"CPU Utilization: {Metrics.CpuUtilization(results):F2}%");
    Console.WriteLine($"Throughput: {Metrics.Throughput(results):F2}");
}