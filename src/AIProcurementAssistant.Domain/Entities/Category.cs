using AIProcurementAssistant.Domain.Common;

namespace AIProcurementAssistant.Domain.Entities;

public class Category : BaseEntity
{
    private Category() { } // For EF Core
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public Category(string name, string? description = null)
    {
        ValidateName(name);
        Name = name;
        Description = description;
    }
    public void Update(string name, string? description = null)
    {
        ValidateName(name);
        Name = name;
        Description = description;
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Category name cannot be empty.");
        }
    }
}
