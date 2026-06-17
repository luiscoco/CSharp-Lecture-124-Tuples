using TuplesPracticeLab.Models;

namespace TuplesPracticeLab.Services;

public static class SampleData
{
    public static List<Product> Products() =>
    [
        new(1, "Laptop", "Computers", 1200m, true),
        new(2, "Monitor", "Computers", 350m, true),
        new(3, "Keyboard", "Accessories", 79.99m, true),
        new(4, "Mouse", "Accessories", 45m, false),
        new(5, "Desk Chair", "Office", 220m, true),
        new(6, "Notebook", "Office", 8.50m, false)
    ];

    public static List<Customer> Customers() =>
    [
        new("Anna", "Smith", "Spain", 450m),
        new("Luis", "Garcia", "Spain", 800m),
        new("Marta", "Dupont", "France", 300m),
        new("John", "Brown", "United States", 1200m)
    ];
}
