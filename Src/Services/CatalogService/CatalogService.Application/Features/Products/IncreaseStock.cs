using CatalogService.Application.Abstractions;
using MediatR;

namespace CatalogService.Application.Features.Products
{
    public static class IncreaseStock
    {
        public record Command(Guid ProductId, int Quantity) : IRequest;

        public sealed class Handler(ICatalogDbContext db) : IRequestHandler<Command>
        {
            public async Task Handle(Command request, CancellationToken ct)
            {
                var product = await db.Products.FindAsync([request.ProductId], ct)
                    ?? throw new KeyNotFoundException($"Product {request.ProductId} not found");

                product.IncreaseStock(request.Quantity);
                await db.SaveChangesAsync(ct);
            }
        }
    }
}
