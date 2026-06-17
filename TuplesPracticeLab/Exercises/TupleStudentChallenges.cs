using TuplesPracticeLab.Services;

namespace TuplesPracticeLab.Exercises;

public static class TupleStudentChallenges
{
    public static void Run()
    {
        Console.WriteLine("Tuple student challenges");
        Console.WriteLine("1. Create a tuple that stores product name and price.");
        Console.WriteLine("2. Create a named tuple that stores customer id, name, and premium status.");
        Console.WriteLine("3. Write a method that returns subtotal, tax, and total as a tuple.");
        Console.WriteLine("4. Deconstruct a method result into separate variables.");
        Console.WriteLine("5. Use tuple deconstruction with discards.");
        Console.WriteLine("6. Create a LINQ Select projection that returns named tuples.");
        Console.WriteLine("7. Create a LINQ GroupBy using a tuple key.");
        Console.WriteLine("8. Create a dictionary that uses a tuple as a composite key.");
        Console.WriteLine("9. Write a tuple switch expression for shipping rules.");
        Console.WriteLine("10. Compare tuples for equality.");
        Console.WriteLine("11. Refactor a method from tuple to record.");
        Console.WriteLine("12. Compare tuples, records, anonymous types, and out parameters.");
    }

    public static void ShowSolutions()
    {
        // 1. Small temporary grouping.
        var product = (Name: "Laptop", Price: 1200m);
        Console.WriteLine($"{product.Name}: {product.Price:C}");

        // 2. Named elements describe what each value means.
        var customer = (Id: 1, Name: "Anna Smith", IsPremium: true);
        Console.WriteLine($"{customer.Id}: {customer.Name}, Premium: {customer.IsPremium}");

        // 3. Returning several related values from a method.
        var invoice = TupleExamples.CalculateInvoice(100m, 0.21m);
        Console.WriteLine($"Invoice total: {invoice.Total:C}");

        // 4. Deconstruction gives separate variables to the caller.
        var (firstName, lastName, email) = TupleExamples.GetUser();
        Console.WriteLine($"{firstName} {lastName}: {email}");

        // 5. Discards ignore values that are not needed.
        var (name, _, price, _) = TupleExamples.GetProduct();
        Console.WriteLine($"{name}: {price:C}");

        // 6. Tuples are useful for local LINQ projections.
        var finalPrices = SampleData.Products().Select(p => (p.Name, FinalPrice: p.Price * 1.21m));
        foreach (var item in finalPrices)
        {
            Console.WriteLine($"{item.Name}: {item.FinalPrice:C}");
        }

        // 7. Tuple keys group by more than one value.
        var grouped = SampleData.Products().GroupBy(p => (p.Category, p.IsAvailable));
        foreach (var group in grouped)
        {
            Console.WriteLine($"{group.Key.Category}, Available: {group.Key.IsAvailable}, Count: {group.Count()}");
        }

        // 8. Tuple keys are practical for small composite lookup keys.
        var quantities = TupleExamples.CreateQuantitiesByCustomerProduct();
        Console.WriteLine($"Quantity: {quantities[(1, 10)]}");

        // 9. Tuple switch expressions can model simple decision tables.
        Console.WriteLine(TupleExamples.GetShippingCategory("Spain", 150m));

        // 10. Tuple equality compares values in order.
        Console.WriteLine((X: 10, Y: 20) == (X: 10, Y: 20));

        // 11. If the data has meaning across the app, use a record.
        var profile = TupleExamples.GetCustomerProfile();
        Console.WriteLine($"{profile.Name}: {profile.Email}");

        // 12. Rule of thumb: tuples for local results, records for reusable domain shapes,
        // anonymous types inside LINQ, and out parameters mainly for Try-style APIs.
        Console.WriteLine("Use the simplest shape that still makes the code clear.");
    }
}
