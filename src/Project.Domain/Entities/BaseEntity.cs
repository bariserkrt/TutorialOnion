namespace Project.Domain.Entities
{
    public abstract class BaseEntity
    {
        public int Id { get; protected set; }
        public DateTimeOffset CreatedDate { get; private set; }
        public DateTimeOffset? UpdatedDate { get; private set; }

        protected BaseEntity()
        {
            CreatedDate = DateTime.UtcNow;
        }
    }
}
