namespace ECommerce.Domain.Enitites.Common
{
    public abstract class BaseEntity<TKey>
    {
        public TKey Id { get; set; } = default;

    }
}
