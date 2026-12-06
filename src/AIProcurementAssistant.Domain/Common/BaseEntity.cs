namespace AIProcurementAssistant.Domain.Common
{
    public abstract class BaseEntity
    {

        protected BaseEntity()
        {
            CreatedAt = DateTime.UtcNow;
        }
        public int Id { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public DateTime? UpdatedAt { get; private set; }
        public DateTime? DeletedAt { get; private set; }
        public bool IsDeleted { get; private set; }

        public void  SoftDelete()
        {
            if (IsDeleted)
            {
                throw new DomainException("Entity is already deleted.");
            }
            IsDeleted = true;
            DeletedAt = DateTime.UtcNow;
        }

    }
}

