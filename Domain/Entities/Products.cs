// Domain/Entities/Product.cs
namespace EnterpriseApp.Domain.Entities;

public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(string name, decimal price)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Nome inválido.");
        if (price <= 0) throw new ArgumentException("Preço deve ser maior que zero.");

        Id = Guid.NewGuid();
        Name = name;
        Price = price;
    }
}
