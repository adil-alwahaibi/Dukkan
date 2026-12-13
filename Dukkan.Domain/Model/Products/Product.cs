using Dukkan.Domain.Entities;

namespace Dukkan.Domain.Model.Products;

public class Product : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public int StockQuantity { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();

    public void ReduceStock(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException("Quantity must be positive.");

        if (quantity > StockQuantity)
            throw new InvalidOperationException(
                $"Only {StockQuantity} left of {Name}.");

        StockQuantity -= quantity;
    }
}
