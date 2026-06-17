using TuplesPracticeLab.Models;
using TuplesPracticeLab.Services;

namespace TuplesPracticeLab.Demos;

public static class BasicTupleSyntaxDemo
{
    public static void Run()
    {
        // A tuple groups multiple values together for a small, temporary result.
        var productInfo = ("Laptop", 1200m);
        Console.WriteLine($"Item1: {productInfo.Item1}");
        Console.WriteLine($"Item2: {productInfo.Item2}");

        // Named tuple elements are much more readable than Item1 and Item2.
        (string Name, decimal Price) product = ("Monitor", 350m);
        Console.WriteLine($"Name: {product.Name}");
        Console.WriteLine($"Price: {product.Price:C}");
    }
}

public static class NamedTupleElementsDemo
{
    public static void Run()
    {
        // Names make the tuple self-documenting where it is used.
        var customer = (Id: 1, Name: "Anna Smith", IsPremium: true);
        var price = (Subtotal: 100m, Tax: 21m, Total: 121m);
        var order = (OrderId: 5001, Status: "Paid", IsShipped: false);

        Console.WriteLine($"Customer {customer.Id}: {customer.Name}, Premium: {customer.IsPremium}");
        Console.WriteLine($"Subtotal: {price.Subtotal:C}, Tax: {price.Tax:C}, Total: {price.Total:C}");
        Console.WriteLine($"Order {order.OrderId}: {order.Status}, Shipped: {order.IsShipped}");
    }
}

public static class ReturnMultipleValuesDemo
{
    public static void Run()
    {
        // A tuple is useful when a method returns a few related values.
        var invoice = TupleExamples.CalculateInvoice(100m, 0.21m);
        Console.WriteLine($"Subtotal: {invoice.Subtotal:C}");
        Console.WriteLine($"Tax: {invoice.Tax:C}");
        Console.WriteLine($"Total: {invoice.Total:C}");
    }
}

public static class TupleDeconstructionDemo
{
    public static (string FirstName, string LastName, string Email) GetUser() => TupleExamples.GetUser();

    public static void Run()
    {
        // Deconstruction splits a tuple into separate variables.
        var (firstName, lastName, email) = GetUser();
        Console.WriteLine($"{firstName} {lastName}: {email}");

        // Explicit types can be used when they improve clarity for beginners.
        (string productName, decimal price) = ("Keyboard", 79.99m);
        Console.WriteLine($"{productName}: {price:C}");
    }
}

public static class TupleDiscardsDemo
{
    public static (string Name, decimal Price) GetProductNameAndPrice()
    {
        // The discard symbol _ means this value is intentionally ignored.
        var (name, _, price, _) = TupleExamples.GetProduct();
        return (name, price);
    }

    public static (decimal Subtotal, decimal Total) GetSubtotalAndTotal(decimal amount)
    {
        // Discards keep deconstruction clean and avoid unused variables.
        var (subtotal, _, total) = TupleExamples.CalculateTotal(amount);
        return (subtotal, total);
    }

    public static void Run()
    {
        var (name, price) = GetProductNameAndPrice();
        Console.WriteLine($"{name}: {price:C}");

        var (subtotal, total) = GetSubtotalAndTotal(100m);
        Console.WriteLine($"Subtotal: {subtotal:C}, Total: {total:C}");
    }
}

public static class TuplesVsOutParametersDemo
{
    public static void Run()
    {
        // out parameters are common in Try-style APIs.
        bool success = TupleExamples.TryCalculateDiscount(100m, out decimal discount, out decimal finalPrice);
        Console.WriteLine($"out parameters -> Success: {success}, Discount: {discount:C}, Final: {finalPrice:C}");

        // A tuple keeps the small result grouped as one return value.
        var result = TupleExamples.CalculateDiscount(100m);
        Console.WriteLine($"tuple -> Success: {result.Success}, Discount: {result.Discount:C}, Final: {result.FinalPrice:C}");
    }
}

public static class RefactorOutToTupleDemo
{
    public static void Run()
    {
        // Multiple out parameters can make call sites harder to scan.
        bool success = TupleExamples.TryAnalyzeOrder(200m, 0.21m, 0.10m, out decimal tax, out decimal discount, out decimal total);
        Console.WriteLine($"out parameters -> Success: {success}, Tax: {tax:C}, Discount: {discount:C}, Total: {total:C}");

        // Named tuple fields make the refactored result easier to consume.
        var result = TupleExamples.AnalyzeOrder(200m, 0.21m, 0.10m);
        Console.WriteLine($"tuple -> Success: {result.Success}, Tax: {result.Tax:C}, Discount: {result.Discount:C}, Total: {result.Total:C}");
    }
}

public static class TuplesVsRecordsDemo
{
    public static void Run()
    {
        // Tuples are good for local, lightweight results.
        var tuple = TupleExamples.GetProductSummaryAsTuple();
        Console.WriteLine($"Tuple: {tuple.Name}, {tuple.Price:C}, {tuple.FinalPrice:C}");

        // Records are better when the result deserves a domain name.
        ProductSummary record = TupleExamples.GetProductSummaryAsRecord();
        Console.WriteLine($"Record: {record.Name}, {record.Price:C}, {record.FinalPrice:C}");
    }
}

public static class TuplesVsAnonymousTypesDemo
{
    public static void Run()
    {
        var products = SampleData.Products();

        // Tuples can be returned from methods more easily than anonymous types.
        var tupleProjection = products.Select(p => (p.Name, FinalPrice: p.Price * 1.21m));

        // Anonymous types are convenient for local LINQ projections.
        var anonymousProjection = products.Select(p => new { p.Name, FinalPrice = p.Price * 1.21m });

        Console.WriteLine("Tuple projection:");
        foreach (var item in tupleProjection)
        {
            Console.WriteLine($"{item.Name}: {item.FinalPrice:C}");
        }

        Console.WriteLine("Anonymous type projection:");
        foreach (var item in anonymousProjection)
        {
            Console.WriteLine($"{item.Name}: {item.FinalPrice:C}");
        }
    }
}

public static class TuplesInLinqSelectDemo
{
    public static void Run()
    {
        var products = SampleData.Products();

        // Tuples work well for short LINQ projections that stay local.
        Print("Name and price", products.Select(p => (p.Name, p.Price)));
        Print("Name and category", products.Select(p => (p.Name, p.Category)));
        Print("Name and final price", products.Select(p => (p.Name, FinalPrice: p.Price * 1.21m)));
        Print("Name and expensive flag", products.Select(p => (p.Name, IsExpensive: p.Price >= 500m)));
        Print("Category, name, price", products.Select(p => (p.Category, p.Name, p.Price)));
    }

    private static void Print<T>(string title, IEnumerable<T> items)
    {
        Console.WriteLine(title);
        foreach (T item in items)
        {
            Console.WriteLine(item);
        }
    }
}

public static class TuplesInGroupByDemo
{
    public static Dictionary<(string Category, bool IsAvailable), (int Count, decimal AveragePrice)> GroupProducts(IEnumerable<Product> products) =>
        TupleExamples.GroupProductsByCategoryAndAvailability(products);

    public static void Run()
    {
        // Tuples can be composite grouping keys.
        var groups = GroupProducts(SampleData.Products());
        foreach (var (key, value) in groups)
        {
            Console.WriteLine($"{key.Category}, Available: {key.IsAvailable}, Count: {value.Count}, Average: {value.AveragePrice:C}");
        }
    }
}

public static class TuplesInOrderingDemo
{
    public static void Run()
    {
        var customers = SampleData.Customers();

        // A tuple key expresses multi-value ordering concisely.
        var tupleOrdered = customers.OrderBy(c => (c.Country, c.LastName, c.FirstName));

        // ThenBy chains can be clearer for beginner students.
        var thenByOrdered = customers
            .OrderBy(c => c.Country)
            .ThenBy(c => c.LastName)
            .ThenBy(c => c.FirstName);

        Print("Tuple key ordering", tupleOrdered);
        Print("ThenBy ordering", thenByOrdered);
    }

    private static void Print(string title, IEnumerable<Customer> customers)
    {
        Console.WriteLine(title);
        foreach (Customer customer in customers)
        {
            Console.WriteLine($"{customer.Country}: {customer.LastName}, {customer.FirstName} ({customer.TotalPurchases:C})");
        }
    }
}

public static class TuplesInDictionariesDemo
{
    public static Dictionary<(int CustomerId, int ProductId), int> CreateQuantities() =>
        TupleExamples.CreateQuantitiesByCustomerProduct();

    public static void Run()
    {
        // Tuples are useful for small composite dictionary keys.
        Dictionary<(int CustomerId, int ProductId), int> quantitiesByCustomerProduct = CreateQuantities();
        quantitiesByCustomerProduct[(3, 30)] = 4;

        var key = (CustomerId: 1, ProductId: 10);
        Console.WriteLine($"Quantity for customer {key.CustomerId}, product {key.ProductId}: {quantitiesByCustomerProduct[key]}");
        Console.WriteLine($"Contains customer 2/product 10: {quantitiesByCustomerProduct.ContainsKey((2, 10))}");

        foreach (var ((customerId, productId), quantity) in quantitiesByCustomerProduct)
        {
            Console.WriteLine($"Customer {customerId}, Product {productId}: {quantity}");
        }
    }
}

public static class TupleEqualityDemo
{
    public static void Run()
    {
        // Tuple equality compares element values. Names do not control equality.
        var point1 = (X: 10, Y: 20);
        var point2 = (X: 10, Y: 20);
        var point3 = (X: 20, Y: 10);

        Console.WriteLine($"point1 == point2: {point1 == point2}");
        Console.WriteLine($"point1 == point3: {point1 == point3}");
        Console.WriteLine($"point1 != point3: {point1 != point3}");

        var a = (Name: "Anna", Age: 30);
        var b = (PersonName: "Anna", Years: 30);
        Console.WriteLine($"Same values with different names: {a == b}");
    }
}

public static class TuplesWithSwitchExpressionsDemo
{
    public static string GetShippingCategory(string country, decimal orderTotal) =>
        TupleExamples.GetShippingCategory(country, orderTotal);

    public static void Run()
    {
        // Tuple patterns make decisions based on more than one value.
        foreach (var test in new[] { ("Spain", 120m), ("Spain", 50m), ("France", 200m), ("Canada", 350m), ("Canada", 80m) })
        {
            Console.WriteLine($"{test.Item1}, {test.Item2:C}: {GetShippingCategory(test.Item1, test.Item2)}");
        }
    }
}

public static class TupleForeachDeconstructionDemo
{
    public static void Run()
    {
        List<(string Name, int Score)> results =
        [
            ("Anna", 92),
            ("Luis", 85),
            ("Marta", 97)
        ];

        // Tuples can be deconstructed directly in foreach loops.
        foreach (var (name, score) in results)
        {
            Console.WriteLine($"{name}: {score}");
        }
    }
}

public static class TuplesWithLocalFunctionsDemo
{
    public static void Run()
    {
        // Local tuple results can reduce boilerplate for private helper logic.
        (decimal Tax, decimal Total) Calculate(decimal subtotal, decimal taxRate)
            => (subtotal * taxRate, subtotal + subtotal * taxRate);

        var (tax, total) = Calculate(100m, 0.21m);
        Console.WriteLine($"Tax: {tax:C}, Total: {total:C}");
    }
}

public static class AsyncTupleDemo
{
    public static async Task RunAsync()
    {
        // Async methods can return tuples inside Task<T>.
        var result = await TupleExamples.GetUserAsync(1);
        Console.WriteLine($"Success: {result.Success}, User: {result.UserName}, Email: {result.Email}");
    }
}

public static class PrivateTuplePublicRecordDemo
{
    public static InvoiceResult CreateInvoice(decimal subtotal, decimal taxRate) =>
        TupleExamples.CreateInvoice(subtotal, taxRate);

    public static void Run()
    {
        // Tuples are excellent internally; records communicate stable public concepts.
        InvoiceResult invoice = CreateInvoice(100m, 0.21m);
        Console.WriteLine($"Subtotal: {invoice.Subtotal:C}, Tax: {invoice.Tax:C}, Total: {invoice.Total:C}");
    }
}

public static class TupleOveruseDemo
{
    public static void Run()
    {
        // Large tuples are hard to read and maintain.
        var data = TupleExamples.GetCustomerData();
        Console.WriteLine($"Large tuple: {data.Name}, {data.Email}, {data.Country}, {data.TotalPurchases:C}");

        // Records provide better structure when the values form a domain concept.
        CustomerProfile profile = TupleExamples.GetCustomerProfile();
        Console.WriteLine($"Record: {profile.Name}, {profile.Email}, {profile.Country}, {profile.TotalPurchases:C}");
    }
}

public static class TupleMutabilityDemo
{
    public static void Run()
    {
        // Value tuples are mutable value types, unlike immutable positional records.
        var product = (Name: "Laptop", Price: 1200m);
        Console.WriteLine($"Original: {product.Name}, {product.Price:C}");

        product.Price = 999m;
        Console.WriteLine($"Modified: {product.Name}, {product.Price:C}");
    }
}

public static class TupleParsingValidationDemo
{
    public static (bool IsValid, int ProductId, string ErrorMessage) ParseProductId(string? input) =>
        TupleExamples.ParseProductId(input);

    public static void Run()
    {
        // A tuple can represent a simple validation result.
        foreach (string input in new[] { "123", "", "abc", "-5" })
        {
            var result = ParseProductId(input);
            Console.WriteLine($"Input '{input}' -> Valid: {result.IsValid}, ProductId: {result.ProductId}, Error: {result.ErrorMessage}");
        }
    }
}

public static class TuplePaginationDemo
{
    public static (IReadOnlyList<Product> Items, int TotalCount, int Page, int PageSize) GetProductsPage(
        IReadOnlyList<Product> products,
        int page,
        int pageSize) =>
        TupleExamples.GetProductsPage(products, page, pageSize);

    public static void Run()
    {
        // Returning collections inside tuples is possible for small private helpers.
        var page = GetProductsPage(SampleData.Products(), page: 2, pageSize: 2);
        Console.WriteLine($"Page {page.Page}, Size {page.PageSize}, Total: {page.TotalCount}");

        foreach (Product product in page.Items)
        {
            Console.WriteLine($"{product.Id}: {product.Name} ({product.Price:C})");
        }
    }
}
