using AutoMapper;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOS.Products;
using ECommerce.Application.Specifications;
using ECommerce.Domain.Contracts;
using ECommerce.Domain.Enitites.Products;

namespace ECommerce.Application.AppServices.Services
{
    internal class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public ProductService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        public async Task<Result<PaginatedResult<ProductDto>>> GetAllProductsAsync(ProductQueryParameters queryParameters, CancellationToken ct = default)
        {
            var specs = new ProductWithTypeAndBrandSpecs(queryParameters);

            var products = await _unitOfWork.GetRepository<Product, int>().GetAllAsync(specs, ct);

            var mappedProducts = _mapper.Map<IReadOnlyList<ProductDto>>(products);

            var countOfAllProducts = await _unitOfWork.GetRepository<Product, int>().CountAsync(new ProductCountSpecification(queryParameters), ct);
            var result = new PaginatedResult<ProductDto>(queryParameters.PageIndex, queryParameters.PageSize, countOfAllProducts, mappedProducts);

            return Result<PaginatedResult<ProductDto>>.Ok(result);
        }
        public async Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default)
        {
            var specs = new ProductWithTypeAndBrandSpecs(id);
            var product = await _unitOfWork.GetRepository<Product, int>().GetByIdAsync(specs, id, ct);

            if (product is null) return Result<ProductDto>.Fail(Error.NotFound());

            return _mapper.Map<ProductDto>(product);
        }

        public async Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct = default)
        {
            var brands = await _unitOfWork.GetRepository<ProductBrand, int>().GetAllAsync(ct);

            //Mapping
            var data = _mapper.Map<IReadOnlyList<BrandDto>>(brands);

            return Result<IReadOnlyList<BrandDto>>.Ok(data);
        }
        public async Task<Result<IReadOnlyList<TypeDto>>> GetAllTypesAsync(CancellationToken ct = default)
        {
            var types = await _unitOfWork.GetRepository<ProductType, int>().GetAllAsync(ct);

            //Mapping
            var data = _mapper.Map<IReadOnlyList<TypeDto>>(types);

            return Result<IReadOnlyList<TypeDto>>.Ok(data);
        }

    }
}
