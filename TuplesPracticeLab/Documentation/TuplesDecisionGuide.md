# Tuples Decision Guide

## 1. What tuples are

A tuple is a small value that groups multiple values together. In modern C#, `ValueTuple` syntax lets you write examples such as `(Name: "Laptop", Price: 1200m)`.

## 2. When tuples are useful

Use tuples for small, local, temporary groupings of related values. They are especially helpful when a private helper method needs to return two or three values.

## Decision table

| Scenario | Use a tuple? | Better alternative if not | Reason | Example |
| --- | --- | --- | --- | --- |
| Return subtotal, tax, total from a private helper | Yes | Record for public API | The values are small and related | `(Subtotal, Tax, Total)` |
| Return a full customer profile | No | `CustomerProfile` record | The data has domain meaning | `record CustomerProfile(...)` |
| LINQ projection used immediately | Yes | Anonymous type also works | The shape is local to the query | `.Select(p => (p.Name, p.Price))` |
| Public API response | Usually no | Record or class | Public contracts should be named | `InvoiceResult` |
| Multiple dictionary key parts | Yes, if simple | Record struct for larger keys | Tuple equality works well for small keys | `(CustomerId, ProductId)` |
| Complex business rules | No | Named methods or strategy classes | Tuple switches can become hard to maintain | `GetShippingCategory(...)` |
| Try-style parsing result | Sometimes | Reusable validation record | Tuple is fine for one local parser | `(IsValid, ProductId, ErrorMessage)` |

## 3. When named tuple elements are important

Prefer named elements in professional code. `invoice.Total` is clearer than `invoice.Item3`, and clear names prepare students for readable LINQ projections.

## 4. When to use tuple deconstruction

Use deconstruction when the caller wants separate variables instead of a grouped value:

```csharp
var (subtotal, tax, total) = CalculateInvoice(100m, 0.21m);
```

## 5. When to use discards

Use `_` when you intentionally ignore a tuple value:

```csharp
var (name, _, price, _) = GetProduct();
```

Do not overuse discards if the tuple contains too many values. That is often a sign that a record would be clearer.

## 6. When tuples are better than out parameters

Tuples keep the result grouped as one return value and avoid extra variables at the call site. `out` parameters remain common in `TryParse`-style APIs.

## 7. When records are better than tuples

Use records when the data has a name, is reused, needs documentation, or appears in public APIs. If the result deserves a name, it probably deserves a record.

## 8. When anonymous types are better than tuples

Anonymous types are convenient inside LINQ queries when the result is not returned from a method. Tuples are easier to return because their type can be written directly.

## 9. Tuple equality

Tuple equality compares element values in order. Element names improve readability, but they do not control equality.

## 10. Tuple mutability

Value tuples are mutable value types. Fields can be reassigned, which can surprise students who expect record-like immutability.

## 11. Tuples in LINQ

Tuples work well in `Select`, `GroupBy`, and simple composite ordering. For larger reports, prefer a named DTO or record.

## 12. Practical rules for professional C# projects

Use tuples locally. Name tuple elements. Avoid large tuples. Prefer records for public APIs and domain concepts. Keep tuple switch expressions small. Use comments to teach the intent, not to repeat the syntax.
