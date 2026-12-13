using Dukkan.Domain.Enums;

namespace Dukkan.Domain.Entities;

public class Payment : BaseEntity
{
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }

    public int OrderId { get; set; }
    public Order Order { get; set; } = null!;
}
