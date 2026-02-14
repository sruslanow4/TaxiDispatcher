using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using TaxiDispatcher;

namespace TaxiDispatcherTests
{
    [TestFixture]
    public class DriverFinderTests
    {
        private DriverFinder _finder;
        private Order _order;

        [SetUp]
        public void Setup()
        {
            _finder = new DriverFinder();

            _finder.AddDriver(new Driver(1, 0, 0));
            _finder.AddDriver(new Driver(2, 1, 1));
            _finder.AddDriver(new Driver(3, 2, 2));
            _finder.AddDriver(new Driver(4, 10, 10));
            _finder.AddDriver(new Driver(5, 5, 5));

            _order = new Order(3, 3);
        }

        [Test]
        public void SimpleAlgorithm_Returns5Drivers()
        {
            var result = _finder.FindNearestDrivers_Simple(_order, 5);
            Assert.That(result.Count, Is.EqualTo(5));  // ← вместо AreEqual
        }

        [Test]
        public void Algorithms_ReturnSameResults()
        {
            var simple = _finder.FindNearestDrivers_Simple(_order, 3);
            var square = _finder.FindNearestDrivers_BySquare(_order, 3);

            var ids1 = simple.Select(d => d.Id).OrderBy(id => id).ToList();
            var ids2 = square.Select(d => d.Id).OrderBy(id => id).ToList();

            Assert.That(ids1, Is.EqualTo(ids2));  // ← вместо AreEqual
        }
    }
}