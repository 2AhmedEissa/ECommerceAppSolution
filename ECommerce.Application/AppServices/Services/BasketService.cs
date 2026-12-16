using AutoMapper;
using ECommerce.Application.AppServices.Contracts;
using ECommerce.Application.Common;
using ECommerce.Application.DTOS.Baskets;
using ECommerce.Domain.Enitites.Baskets;

namespace ECommerce.Application.AppServices.Services
{
    internal class BasketService : IBasketService
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public BasketService(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basketDto, TimeSpan? ttl = null, CancellationToken ct = default)
        {
            var basket = _mapper.Map<CustomerBasket>(basketDto);
            var result = await _basketRepository.CreateOrUpdateBasketAsync(basket, ttl, ct);

            return result == null ? Result<BasketDto>.Fail(Error.Faliure("BasketCreate.Failure", "Cannot Create Or Update Basket")) :
                                    Result<BasketDto>.Ok(basketDto);
        }

        public async Task<Result<bool>> DeleteBasketAsync(string basketId, CancellationToken ct = default)
        {
            var result = await _basketRepository.DeleteBasketAsync(basketId, ct);
            return result ? Result<bool>.Ok(true) :
                            Result<bool>.Fail(Error.Faliure("BasketDelete.Failure", "Cannot Delete Basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await _basketRepository.GetBasketAsync(basketId, ct);
            return basket == null ? Result<BasketDto>.Fail(Error.NotFound("Basket Not Found")) :
                                    _mapper.Map<BasketDto>(basket);
        }
    }
}
