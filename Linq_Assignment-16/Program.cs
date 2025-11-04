public class Person
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int Age { get; set; }
    public string? Email { get; set; }
}
public class Order
{
    public int OrderId { get; set; }
    public int PersonId { get; set; }
    public double Amount { get; set; }
    public DateOnly OrderDate { get; set; }


}
internal class Program
{
    private static void Main(string[] args)
    {
        List<Person> people = new List<Person>
        {
            new Person { Id = 1,Name="Alice",Age=30,Email="Alice@example.com" },
            new Person { Id = 2,Name="Bob",Age=25 },
            new Person { Id = 3,Name="Charlie",Age=35,Email="Charlie@example.com" },
            new Person { Id = 4,Name="Diana",Age=40,Email="Diana@example.com" } };

        List<Order> orders = new List<Order> {
            new Order{OrderId=1, PersonId=1,Amount=100,OrderDate=DateOnly.Parse("2025-01-15")},
            new Order{OrderId=2, PersonId=2,Amount=50,OrderDate=DateOnly.Parse("2025-02-20") },
            new Order{OrderId=3,PersonId=1,Amount=75,OrderDate=DateOnly.Parse("2025-03-05") },
            new Order{OrderId=4,PersonId=3,Amount=120,OrderDate=DateOnly.Parse("2025-03-15") },
            new Order{OrderId=5,PersonId=4,Amount=200,OrderDate=DateOnly.Parse("2025-04-10") } };

        var joinedTable = people.Join(orders, p => p.Id, o => o.PersonId, (p, o) =>
        new { p.Id, p.Name, p.Age, p.Email, o.OrderId, o.Amount, o.OrderDate });

        Console.WriteLine("Result After Joining Two Tables:");
        foreach (var r in joinedTable)
        {
            Console.WriteLine($"{r.Id}\t {r.Name} \t{r.Age}\t{r.Email}\t{r.OrderId}\t{r.Amount}\t{r.OrderDate}");
        }

        var query1 = joinedTable.GroupBy(e => e.Id).Select(g =>
        new
        {
            Id = g.Key,
            Name = g.First().Name,
            Total_Orders = g.Count(),
            Total_Amount = g.Sum(e => e.Amount),
        });
        Console.WriteLine("");
        Console.WriteLine("Total Number of Orders and Sum of orders for each person");

        foreach (var r in query1)
        {
            Console.WriteLine($"{r.Id}\t{r.Name}\t{r.Total_Orders}\t{r.Total_Amount}");
        }
        var Avg = joinedTable.Where(e => e.Age > 30).Average(e => e.Amount);
        Console.WriteLine("Average order Amount for people older than 30:" + Avg);
        var query2 = joinedTable.GroupBy(e => e.Id).Select(g =>
        new
        {
            Id = g.Key,
            Name = g.First().Name,
            MinimumOrder = g.Min(e => e.Amount),
            AverageOrder = g.Average(e => e.Amount),
            MaximumOrder = g.Max(e => e.Amount)
        });
        Console.WriteLine();
        Console.WriteLine("Minimum Average Maximum Order per Person");
        foreach (var r in query2)
        {
            Console.WriteLine($"{r.Name}\t{r.MinimumOrder}\t{r.AverageOrder}\t{r.MaximumOrder}");
        }

        Order order = orders.FirstOrDefault(e => e.OrderDate == DateOnly.Parse("2025-03-05"));
        Console.WriteLine("Order on March 5 2025");
        Console.WriteLine($"{order.OrderId}\t{order.Amount}\t{order.PersonId}\t");

        Order order1 = orders.FirstOrDefault(e => e.Amount > 150);
        Console.WriteLine("First Order Greater Than 150rs");
        if (order1 != null)
        {
            Console.WriteLine($"{order.OrderId}\t{order.Amount}\t{order.PersonId}\t");
        }
        else
        {
            Console.WriteLine("Order Not Found");
        }

        bool AllPeople = people.All(e => orders.Any(o => o.PersonId == e.Id));
        if (AllPeople)
        {
            Console.WriteLine("All People have atleast one order");
        }
        else
        {
            Console.WriteLine("some people dont have orders");
        }
        bool OrderWithAmount = orders.Any(o => o.Amount > 250);
        if (OrderWithAmount)
        {
            Console.WriteLine("Some Orders are there with amount greater than 250");
        }
        else
        {
            Console.WriteLine("No Order is there with Amount Greater than 250");
        }
        Dictionary<string, List<Order>> orders1 = new Dictionary<string, List<Order>>();
        foreach (var r in joinedTable)
        {
            if (orders1.ContainsKey(r.Name))
            {
                orders1[r.Name].Add(new Order { OrderId = r.OrderId, PersonId = r.Id, Amount = r.Amount, OrderDate = r.OrderDate });
            }
            else
            {
                orders1.Add(r.Name, new List<Order> {
                new Order{
                    OrderId = r.OrderId,
                    PersonId = r.Id,
                    Amount = r.Amount,
                    OrderDate = r.OrderDate
                }
                });
            }


        }
        Console.WriteLine("After Converting To Dictionary Total Number Of Orders Each person have");
        foreach (var item in orders1)
        {
            Console.WriteLine($"{item.Key}\t{item.Value.Count()}");
        }


    }
}