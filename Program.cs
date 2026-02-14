using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using System.Collections.Generic;

namespace TaxiDispatcher.Benchmark
{
    public class DriverFinderBenchmark
    {
        private DriverFinder _finder;
        private Order _order;

        [GlobalSetup]
        public void Setup()
        {
            _finder = new DriverFinder();

            // Добавляем 1000 водителей для теста производительности
            for (int i = 0; i < 1000; i++)
            {
                _finder.AddDriver(new Driver(i, i % 100, i / 100));
            }

            _order = new Order(50, 50);
        }

        [Benchmark]
        public List<Driver> SimpleAlgorithm()
        {
            return _finder.FindNearestDrivers_Simple(_order, 5);
        }

        [Benchmark]
        public List<Driver> SquareAlgorithm()
        {
            return _finder.FindNearestDrivers_BySquare(_order, 5);
        }

        [Benchmark]
        public List<Driver> PriorityQueueAlgorithm()
        {
            return _finder.FindNearestDrivers_PriorityQueue(_order, 5);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            var summary = BenchmarkRunner.Run<DriverFinderBenchmark>();
        }
    }
}