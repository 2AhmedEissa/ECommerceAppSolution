using ECommerce.API.Attributes;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOS.Products;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ApiBaseController
    {
        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }
        #region Get All Products
        [HttpGet]
        [RedisCache(90)]
        public async Task<ActionResult<PaginatedResult<ProductDto>>> GetAllProducts([FromQuery] ProductQueryParameters queryParameters, CancellationToken ct)
        {
            var result = await _productService.GetAllProductsAsync(queryParameters);
            return ToActionResult(result);
        }
        #endregion

        #region Get Product By Id
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductDto), 200)]
        [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]


        public async Task<ActionResult<ProductDto>> GetProduct(int id, CancellationToken ct)
        {
            var result = await _productService.GetProductByIdAsync(id, ct);
            return ToActionResult<ProductDto>(result);
        }
        #endregion

        #region Get All Types
        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<TypeDto>>> GetAllTypes(CancellationToken ct)
        {
            return ToActionResult(await _productService.GetAllTypesAsync(ct));
        }
        #endregion

        #region Get All Brands 
        [HttpGet("brands")]
        public async Task<ActionResult<IReadOnlyList<BrandDto>>> GetAllBrands(CancellationToken ct)
        {
            return ToActionResult(await _productService.GetAllBrandsAsync(ct));
        }
        #endregion
    }
}
