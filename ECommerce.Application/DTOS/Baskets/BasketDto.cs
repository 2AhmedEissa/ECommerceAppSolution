namespace ECommerce.Application.DTOS.Baskets
{
    public class BasketDto
    {
        public string Id { get; set; } = default;
        public ICollection<BasketItemDto> Items { get; set; } = [];
    }
}
