

using CpuScheduler.Models;

namespace CpuScheduler.Algorithms;

public static class RoundRobin
{
    public static List<Process> Run(List<Process> processes, int timeQuantum = 2)
    {
        var queue = new Queue<Process>(processes
            .Select(p => p.Clone())
            .OrderBy(p => p.ArrivalTime));

        var ready = new Queue<Process>();
        var completed = new List<Process>();
        int currentTime = 0;

        while (queue.Count > 0 || ready.Count > 0)
        {
            while (queue.Count > 0 && queue.Peek().ArrivalTime <= currentTime)
                ready.Enqueue(queue.Dequeue());

            if (ready.Count == 0)
            {
                currentTime = queue.Peek().ArrivalTime;
                continue;
            }

            var process = ready.Dequeue();
            int runTime = Math.Min(timeQuantum, process.RemainingTime);
            process.RemainingTime -= runTime;
            currentTime += runTime;

            while (queue.Count > 0 && queue.Peek().ArrivalTime <= currentTime)
                ready.Enqueue(queue.Dequeue());

            if (process.RemainingTime > 0)
            {
                ready.Enqueue(process);
            }
            else
            {
                process.CompletionTime = currentTime;
                process.TurnaroundTime = process.CompletionTime - process.ArrivalTime;
                process.WaitingTime = process.TurnaroundTime - process.BurstTime;
                completed.Add(process);
            }
        }

        return completed;
    }
}