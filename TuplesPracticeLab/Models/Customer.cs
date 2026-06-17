namespace TuplesPracticeLab.Models;

public sealed record Customer(
    string FirstName,
    string LastName,
    string Country,
    decimal TotalPurchases);
