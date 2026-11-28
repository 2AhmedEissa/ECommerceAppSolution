using ECommerce.Domain.Enitites.Common;

namespace ECommerce.Domain.Enitites.Products
{
    public class ProductType : BaseEntity<int>
    {
        public string Name { get; set; } = default!;
    }
}
