using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DotnetAssignment16_LINQ_Aggregation
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            var orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 2, Amount = 50, OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 1, Amount = 75, OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            LINQOperations.AggregationOperations(people, orders);
            LINQOperations.ElementOperators(orders);
            LINQOperations.QuantifierOperators(people, orders);
            LINQOperations.CollectionConversion(people, orders);

            Console.ReadLine();
        }
    }
}
