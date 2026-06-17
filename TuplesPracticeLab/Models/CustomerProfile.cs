namespace TuplesPracticeLab.Models;

public sealed record CustomerProfile(
    int Id,
    string Name,
    string Email,
    string Country,
    bool IsPremium,
    decimal TotalPurchases,
    DateTime CreatedAt);
