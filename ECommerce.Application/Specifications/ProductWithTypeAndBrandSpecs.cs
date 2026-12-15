using ECommerce.Application.Common;
using ECommerce.Domain.Enitites.Products;

namespace ECommerce.Application.Specifications
{
    internal class ProductWithTypeAndBrandSpecs : BaseSpecification<Product, int>
    {
        //Get All
        public ProductWithTypeAndBrandSpecs(ProductQueryParameters queryParameters)
            : base(p => (!queryParameters.BrandId.HasValue || p.BrandId == queryParameters.BrandId.Value)
                     && (!queryParameters.TypeId.HasValue || p.TypeId == queryParameters.TypeId.Value)
                     && (string.IsNullOrWhiteSpace(queryParameters.SearchValue) || p.Name.ToLower().Contains(queryParameters.SearchValue.ToLower())))
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);

            switch (queryParameters.Sort)
            {
                case ProductSortingOptions.NameAsc:
                    AddOrderBy(p => p.Name);
                    break;
                case ProductSortingOptions.NameDesc:
                    AddOrderByDescending(p => p.Name);
                    break;
                case ProductSortingOptions.PriceAsc:
                    AddOrderBy(p => p.Price);
                    break;
                case ProductSortingOptions.PriceDesc:
                    AddOrderByDescending(p => p.Price);
                    break;
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }

            ApplyPagination(queryParameters.PageSize, queryParameters.PageIndex);
        }
        //Get By Id
        public ProductWithTypeAndBrandSpecs(int id) : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
        }
    }
}