using System;

namespace ThreadOrchestrator
{
    public class Pool
    {
        public event Action<string>? OnEvent;

        private readonly int _workersCount;

        public Pool(int workersCount = 4)
        {
            _workersCount = workersCount;
        }

        public void Start()
        {
            for (int i = 1; i <= _workersCount; i++)
            {
                OnEvent?.Invoke($"Воркер {i} ЗАПУЩЕН");
            }
        }

        public void Stop()
        {
            for (int i = 1; i <= _workersCount; i++)
            {
                OnEvent?.Invoke($"Воркер {i} ОСТАНОВЛЕН");
            }
        }
    }
}