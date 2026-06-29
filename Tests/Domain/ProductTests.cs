// Tests/Domain/ProductTests.cs
using Xunit;
using EnterpriseApp.Domain.Entities;

namespace EnterpriseApp.Tests.Domain;

public class ProductTests
{
    [Fact]
    public void CreateProduct_WithValidData_ShouldInitializeCorrectly()
    {
        // Act
        var product = new Product("Notebook", 4500.00m);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Notebook", product.Name);
    }

    [Fact]
    public void CreateProduct_WithNegativePrice_ShouldThrowException()
    {
        // Act & Assert
        Assert.Throws<ArgumentException>(() => new Product("Notebook", -50));
    }
}
