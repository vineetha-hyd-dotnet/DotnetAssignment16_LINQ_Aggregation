using System;
using System.Collections.Generic;
using System.Linq;

namespace DotnetAssignment16_LINQ_Aggregation
{
    public class LINQOperations
    {
        public static void AggregationOperations(List<Person> people, List<Order> orders)
        {
            var query = from person in people
                        join order in orders on person.Id equals order.PersonId into personOrders
                        select new
                        {
                            person.Name,
                            TotalOrders = personOrders.Count(),
                            TotalAmount = personOrders.Sum(o => o.Amount),
                            AverageAmount = personOrders.Any() ? personOrders.Average(o => o.Amount) : 0
                        };

            Console.WriteLine("\n--- Aggregation Operations ---");
            foreach (var item in query)
            {
                Console.WriteLine($"{item.Name}: Orders = {item.TotalOrders}, Total = {item.TotalAmount}, Avg = {item.AverageAmount}");
            }

            var avgOver30 = (from person in people
                             where person.Age > 30
                             join order in orders on person.Id equals order.PersonId
                             select order.Amount).Average();
            Console.WriteLine($"\nAverage order amount for people over 30: {avgOver30}");
            var stats = people
     .GroupJoin(orders,
         p => p.Id,
         o => o.PersonId,
         (p, personOrders) => new
         {
             p.Name,
             Min = personOrders.Any() ? personOrders.Min(o => o.Amount) : 0,
             Max = personOrders.Any() ? personOrders.Max(o => o.Amount) : 0,
             Avg = personOrders.Any() ? personOrders.Average(o => o.Amount) : 0
         });

            Console.WriteLine("\nMin, Max, and Average Order Amount per Person:");
            foreach (var s in stats)
                Console.WriteLine($"{s.Name}: Min={s.Min}, Max={s.Max}, Avg={s.Avg}");
        }

        public static void ElementOperators(List<Order> orders)
        {
            Console.WriteLine("\n--- Element Operators ---");

            var specificDate = new DateTime(2025, 3, 5);
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == specificDate);
            Console.WriteLine(orderOnDate != null
                ? $"Order on {specificDate:d}: {orderOnDate.Amount}"
                : $"No order found on {specificDate:d}");

            var firstOver150 = orders.FirstOrDefault(o => o.Amount > 150);
            Console.WriteLine(firstOver150 != null
                ? $"First order > 150: {firstOver150.Amount} on {firstOver150.OrderDate:d}"
                : "No order with amount > 150 found");
        }

        public static void QuantifierOperators(List<Person> people, List<Order> orders)
        {
            Console.WriteLine("\n--- Quantifier Operators ---");

            bool allPlaced = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people placed at least one order: {allPlaced}");

            bool anyGreater250 = orders.Any(o => o.Amount > 250);
            Console.WriteLine($"Any order greater than 250: {anyGreater250}");
        }

        public static void CollectionConversion(List<Person> people, List<Order> orders)
        {
            Console.WriteLine("\n--- Collection Conversion ---");

            var dict = people.ToDictionary(
                p => p.Name,
                p => orders.Where(o => o.PersonId == p.Id).ToList()
            );

            foreach (var kvp in dict)
            {
                Console.WriteLine($"{kvp.Key} has {kvp.Value.Count} orders.");
            }
        }
    }



}