
namespace ECommerceSalesAnalytics
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Order> orders = new List<Order>
            {
                new Order { OrderId = 101, CustomerName = "Anbu", Category = "Electronics", TotalAmount = 1200.00m, IsDelivered = true },
                new Order { OrderId = 102, CustomerName = "Babu", Category = "Books", TotalAmount = 45.50m, IsDelivered = true },
                new Order { OrderId = 103, CustomerName = "Chitra", Category = "Clothing", TotalAmount = 150.00m, IsDelivered = false },
                new Order { OrderId = 104, CustomerName = "Riyaz", Category = "Electronics", TotalAmount = 350.00m, IsDelivered = true },
                new Order { OrderId = 105, CustomerName = "David", Category = "Electronics", TotalAmount = 800.00m, IsDelivered = false },
                new Order { OrderId = 106, CustomerName = "Bavani", Category = "Clothing", TotalAmount = 90.00m, IsDelivered = true }
            };

            Console.WriteLine("E-COMMERCE SALES ANALYTICS");
            Console.WriteLine("==========================");

            Console.WriteLine("\n1. All Delivered Orders");

            var deliveredOrders = orders.Where(o => o.IsDelivered);

            deliveredOrders.ToList().ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));

            Console.WriteLine("\n2. Orders Above 500");

            var highValueOrders = orders.Where(o => o.TotalAmount > 500);

            highValueOrders.ToList().ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));

            Console.WriteLine("\n3. Total Sales Amount");

            decimal totalSales = orders.Sum(o => o.TotalAmount);

            Console.WriteLine(totalSales);

            Console.WriteLine("\n4. Total Number of Orders");

            Console.WriteLine(orders.Count());

            Console.WriteLine("\n5. Category Wise Sales");

            var categorySales = orders
                .GroupBy(o => o.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Total = g.Sum(o => o.TotalAmount)
                });

            categorySales.ToList().ForEach(c =>
                Console.WriteLine($"{c.Category} - {c.Total}"));

            Console.WriteLine("\n6. Orders Sorted by Amount");

            var sortedOrders = orders.OrderByDescending(o => o.TotalAmount);

            sortedOrders.ToList().ForEach(o =>
                Console.WriteLine($"{o.CustomerName} - {o.TotalAmount}"));
        }
    }
}
