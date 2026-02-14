using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TaxiDispatcher
{
    public class DriverFinder
    {
        private List<Driver> _drivers = new List<Driver>();

        public void AddDriver(Driver driver)
        {
            _drivers.Add(driver);
        }

        public List<Driver> GetAllDrivers()
        {
            return _drivers;
        }

        // АЛГОРИТМ 1: Простой перебор
        public List<Driver> FindNearestDrivers_Simple(Order order, int count = 5)
        {
            return _drivers
                .Select(d => new { Driver = d, Distance = GetDistance(d, order) })
                .OrderBy(x => x.Distance)
                .Take(count)
                .Select(x => x.Driver)
                .ToList();
        }

        // АЛГОРИТМ 2: Поиск по квадрату
        public List<Driver> FindNearestDrivers_BySquare(Order order, int count = 5)
        {
            var result = new List<Driver>();
            int radius = 0;
            int maxRadius = 100;

            while (result.Count < count && radius < maxRadius)
            {
                foreach (var driver in _drivers)
                {
                    if (Math.Abs(driver.X - order.X) <= radius &&
                        Math.Abs(driver.Y - order.Y) <= radius)
                    {
                        if (!result.Contains(driver))
                            result.Add(driver);
                    }
                }
                radius++;
            }

            return result.Take(count).ToList();
        }

        // АЛГОРИТМ 3: С приоритетной очередью
        public List<Driver> FindNearestDrivers_PriorityQueue(Order order, int count = 5)
        {
            var distances = new List<(Driver driver, int distance)>();

            foreach (var driver in _drivers)
            {
                int dist = GetDistance(driver, order);
                distances.Add((driver, dist));
            }

            distances.Sort((a, b) => a.distance.CompareTo(b.distance));
            return distances.Take(count).Select(x => x.driver).ToList();
        }

        private int GetDistance(Driver driver, Order order)
        {
            return Math.Abs(driver.X - order.X) + Math.Abs(driver.Y - order.Y);
        }

        public void ClearDrivers()
        {
            _drivers.Clear();
        }
    }
}
