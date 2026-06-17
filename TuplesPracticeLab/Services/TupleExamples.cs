using TuplesPracticeLab.Models;

namespace TuplesPracticeLab.Services;

public static class TupleExamples
{
    public static (decimal Subtotal, decimal Tax, decimal Total) CalculateInvoice(decimal amount, decimal taxRate)
    {
        decimal tax = amount * taxRate;
        return (amount, tax, amount + tax);
    }

    public static (string FirstName, string LastName, string Email) GetUser() =>
        ("Anna", "Smith", "anna.smith@example.com");

    public static (string Name, string Category, decimal Price, bool IsAvailable) GetProduct() =>
        ("Laptop", "Computers", 1200m, true);

    public static (decimal Subtotal, decimal Tax, decimal Total) CalculateTotal(decimal amount) =>
        CalculateInvoice(amount, 0.21m);

    public static bool TryCalculateDiscount(decimal price, out decimal discount, out decimal finalPrice)
    {
        if (price <= 0)
        {
            discount = 0m;
            finalPrice = 0m;
            return false;
        }

        discount = price * 0.10m;
        finalPrice = price - discount;
        return true;
    }

    public static (bool Success, decimal Discount, decimal FinalPrice) CalculateDiscount(decimal price)
    {
        if (!TryCalculateDiscount(price, out decimal discount, out decimal finalPrice))
        {
            return (false, 0m, 0m);
        }

        return (true, discount, finalPrice);
    }

    public static bool TryAnalyzeOrder(
        decimal subtotal,
        decimal taxRate,
        decimal discountRate,
        out decimal tax,
        out decimal discount,
        out decimal total)
    {
        if (subtotal < 0 || taxRate < 0 || discountRate < 0)
        {
            tax = 0m;
            discount = 0m;
            total = 0m;
            return false;
        }

        tax = subtotal * taxRate;
        discount = subtotal * discountRate;
        total = subtotal + tax - discount;
        return true;
    }

    public static (bool Success, decimal Tax, decimal Discount, decimal Total) AnalyzeOrder(
        decimal subtotal,
        decimal taxRate,
        decimal discountRate)
    {
        bool success = TryAnalyzeOrder(subtotal, taxRate, discountRate, out decimal tax, out decimal discount, out decimal total);
        return (success, tax, discount, total);
    }

    public static ProductSummary GetProductSummaryAsRecord()
    {
        var tuple = GetProductSummaryAsTuple();
        return new ProductSummary(tuple.Name, tuple.Price, tuple.FinalPrice);
    }

    public static (string Name, decimal Price, decimal FinalPrice) GetProductSummaryAsTuple() =>
        ("Monitor", 350m, 350m * 1.21m);

    public static bool AreSamePoint((int X, int Y) first, (int X, int Y) second) => first == second;

    public static Dictionary<(string Category, bool IsAvailable), (int Count, decimal AveragePrice)> GroupProductsByCategoryAndAvailability(
        IEnumerable<Product> products) =>
        products
            .GroupBy(p => (p.Category, p.IsAvailable))
            .ToDictionary(
                g => g.Key,
                g => (g.Count(), g.Average(p => p.Price)));

    public static Dictionary<(int CustomerId, int ProductId), int> CreateQuantitiesByCustomerProduct() =>
        new()
        {
            [(1, 10)] = 2,
            [(1, 20)] = 1,
            [(2, 10)] = 5
        };

    public static string GetShippingCategory(string country, decimal orderTotal) =>
        (country, orderTotal) switch
        {
            ("Spain", >= 100m) => "Free domestic shipping",
            ("Spain", _) => "Standard domestic shipping",
            ("France", >= 150m) => "Free EU shipping",
            (_, >= 300m) => "Free international shipping",
            _ => "Standard international shipping"
        };

    public static async Task<(bool Success, string UserName, string Email)> GetUserAsync(int userId)
    {
        await Task.Delay(100);

        return userId > 0
            ? (true, "Anna Smith", "anna.smith@example.com")
            : (false, string.Empty, string.Empty);
    }

    public static InvoiceResult CreateInvoice(decimal subtotal, decimal taxRate)
    {
        var (tax, total) = CalculateTaxAndTotal(subtotal, taxRate);
        return new InvoiceResult(subtotal, tax, total);
    }

    private static (decimal Tax, decimal Total) CalculateTaxAndTotal(decimal subtotal, decimal taxRate)
    {
        decimal tax = subtotal * taxRate;
        return (tax, subtotal + tax);
    }

    public static (int Id, string Name, string Email, string Country, bool IsPremium, decimal TotalPurchases, DateTime CreatedAt) GetCustomerData() =>
        (1, "Anna Smith", "anna@example.com", "Spain", true, 1250m, new DateTime(2026, 1, 15));

    public static CustomerProfile GetCustomerProfile()
    {
        var data = GetCustomerData();
        return new CustomerProfile(data.Id, data.Name, data.Email, data.Country, data.IsPremium, data.TotalPurchases, data.CreatedAt);
    }

    public static (bool IsValid, int ProductId, string ErrorMessage) ParseProductId(string? input)
    {
        if (string.IsNullOrWhiteSpace(input))
        {
            return (false, 0, "Product id is required.");
        }

        if (!int.TryParse(input, out int productId) || productId <= 0)
        {
            return (false, 0, "Product id must be a positive whole number.");
        }

        return (true, productId, string.Empty);
    }

    public static (IReadOnlyList<Product> Items, int TotalCount, int Page, int PageSize) GetProductsPage(
        IReadOnlyList<Product> products,
        int page,
        int pageSize)
    {
        int safePage = Math.Max(1, page);
        int safePageSize = Math.Max(1, pageSize);

        IReadOnlyList<Product> items = products
            .Skip((safePage - 1) * safePageSize)
            .Take(safePageSize)
            .ToList();

        return (items, products.Count, safePage, safePageSize);
    }
}
