using AIProcurementAssistant.Domain.Common;
using AIProcurementAssistant.Domain.Enums;

namespace AIProcurementAssistant.Domain.Entities;

public class StockMovement : BaseEntity
{
    /// <summary>
    /// For EF Core only. Cannot be called from code.
    /// Sadece EF Core için. Kod içinden çağrılamaz.
    /// </summary>
    private StockMovement() { }

    /// <summary>
    /// Creates a new stock movement. Only Product can call this.
    /// Yeni stok hareketi oluşturur. Sadece Product çağırabilir.
    /// </summary>
    internal StockMovement(int quantity, MovementType type, string? description)
    {
        if (quantity <= 0)
            throw new DomainException("Quantity must be greater than zero.");

        Quantity = quantity;
        Type = type;
        Description = description;
    }

    public int ProductId { get; private set; }
    public int Quantity { get; private set; }
    public MovementType Type { get; private set; }
    public string? Description { get; private set; }
}