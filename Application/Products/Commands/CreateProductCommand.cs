// Application/Products/Commands/CreateProductCommand.cs
using EnterpriseApp.Application.Interfaces;
using EnterpriseApp.Domain.Entities;

namespace EnterpriseApp.Application.Products.Commands;

public record CreateProductCommand(string Name, decimal Price);

public class CreateProductCommandHandler
{
    private readonly IApplicationDbContext _context;
    private readonly IMessageBus _messageBus;

    public CreateProductCommandHandler(IApplicationDbContext context, IMessageBus messageBus)
    {
        _context = context;
        _messageBus = messageBus;
    }

    public async Task<Guid> Handle(CreateProductCommand command, CancellationToken cancellationToken)
    {
        var product = new Product(command.Name, command.Price);

        _context.Products.Add(product);
        await _context.SaveChangesAsync(cancellationToken);

        // Dispara evento para o RabbitMQ de forma assíncrona
        _messageBus.Publish(product, "product-created-queue");

        return product.Id;
    }
}
