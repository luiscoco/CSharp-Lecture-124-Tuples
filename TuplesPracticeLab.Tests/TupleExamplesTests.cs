using TuplesPracticeLab.Demos;
using TuplesPracticeLab.Services;

namespace TuplesPracticeLab.Tests;

[TestClass]
public sealed class TupleExamplesTests
{
    [TestMethod]
    public void CalculateInvoice_ReturnsSubtotalTaxAndTotal()
    {
        // Arrange
        decimal amount = 100m;
        decimal taxRate = 0.21m;

        // Act
        var result = TupleExamples.CalculateInvoice(amount, taxRate);

        // Assert
        Assert.AreEqual(100m, result.Subtotal);
        Assert.AreEqual(21m, result.Tax);
        Assert.AreEqual(121m, result.Total);
    }

    [TestMethod]
    public void TupleDeconstruction_ProducesExpectedValues()
    {
        // Arrange and Act
        var (firstName, lastName, email) = TupleDeconstructionDemo.GetUser();

        // Assert
        Assert.AreEqual("Anna", firstName);
        Assert.AreEqual("Smith", lastName);
        Assert.AreEqual("anna.smith@example.com", email);
    }

    [TestMethod]
    public void DiscardsExample_KeepsOnlyNeededValues()
    {
        // Arrange and Act
        var (name, price) = TupleDiscardsDemo.GetProductNameAndPrice();

        // Assert
        Assert.AreEqual("Laptop", name);
        Assert.AreEqual(1200m, price);
    }

    [TestMethod]
    public void AnalyzeOrder_ReturnsCorrectTupleResult()
    {
        // Arrange
        decimal subtotal = 200m;
        decimal taxRate = 0.21m;
        decimal discountRate = 0.10m;

        // Act
        var result = TupleExamples.AnalyzeOrder(subtotal, taxRate, discountRate);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(42m, result.Tax);
        Assert.AreEqual(20m, result.Discount);
        Assert.AreEqual(222m, result.Total);
    }

    [TestMethod]
    public void TupleEquality_ReturnsTrueForSameValues()
    {
        // Arrange
        var first = (X: 10, Y: 20);
        var second = (X: 10, Y: 20);

        // Act
        bool areEqual = TupleExamples.AreSamePoint(first, second);

        // Assert
        Assert.IsTrue(areEqual);
    }

    [TestMethod]
    public void TupleEquality_ReturnsFalseForDifferentValues()
    {
        // Arrange
        var first = (X: 10, Y: 20);
        var second = (X: 20, Y: 10);

        // Act
        bool areEqual = TupleExamples.AreSamePoint(first, second);

        // Assert
        Assert.IsFalse(areEqual);
    }

    [TestMethod]
    public void GroupByTupleKey_GroupsProductsCorrectly()
    {
        // Arrange
        var products = SampleData.Products();

        // Act
        var groups = TuplesInGroupByDemo.GroupProducts(products);

        // Assert
        Assert.AreEqual(2, groups[("Computers", true)].Count);
        Assert.AreEqual(1, groups[("Accessories", false)].Count);
    }

    [TestMethod]
    public void DictionaryWithTupleKey_RetrievesCorrectQuantity()
    {
        // Arrange
        var quantities = TuplesInDictionariesDemo.CreateQuantities();

        // Act
        int quantity = quantities[(1, 10)];

        // Assert
        Assert.AreEqual(2, quantity);
    }

    [TestMethod]
    public void SwitchExpression_ReturnsCorrectShippingCategory()
    {
        // Arrange
        string country = "Spain";
        decimal orderTotal = 120m;

        // Act
        string category = TuplesWithSwitchExpressionsDemo.GetShippingCategory(country, orderTotal);

        // Assert
        Assert.AreEqual("Free domestic shipping", category);
    }

    [TestMethod]
    public void ParseProductId_ReturnsSuccessForValidInput()
    {
        // Arrange
        string input = "123";

        // Act
        var result = TupleParsingValidationDemo.ParseProductId(input);

        // Assert
        Assert.IsTrue(result.IsValid);
        Assert.AreEqual(123, result.ProductId);
        Assert.AreEqual(string.Empty, result.ErrorMessage);
    }

    [TestMethod]
    public void ParseProductId_ReturnsFailureForInvalidInput()
    {
        // Arrange
        string input = "abc";

        // Act
        var result = TupleParsingValidationDemo.ParseProductId(input);

        // Assert
        Assert.IsFalse(result.IsValid);
        Assert.AreEqual(0, result.ProductId);
        Assert.AreNotEqual(string.Empty, result.ErrorMessage);
    }

    [TestMethod]
    public void PaginationTuple_ReturnsCorrectItemsAndTotalCount()
    {
        // Arrange
        var products = SampleData.Products();

        // Act
        var page = TuplePaginationDemo.GetProductsPage(products, page: 2, pageSize: 2);

        // Assert
        Assert.AreEqual(6, page.TotalCount);
        Assert.HasCount(2, page.Items);
        Assert.AreEqual("Keyboard", page.Items[0].Name);
        Assert.AreEqual(2, page.Page);
        Assert.AreEqual(2, page.PageSize);
    }

    [TestMethod]
    public void PublicInvoiceResultRecord_ReturnsExpectedValues()
    {
        // Arrange
        decimal subtotal = 100m;
        decimal taxRate = 0.21m;

        // Act
        var invoice = PrivateTuplePublicRecordDemo.CreateInvoice(subtotal, taxRate);

        // Assert
        Assert.AreEqual(100m, invoice.Subtotal);
        Assert.AreEqual(21m, invoice.Tax);
        Assert.AreEqual(121m, invoice.Total);
    }
}
