using AutoMapper;
using ECommerce.Application.DTOS.Baskets;
using ECommerce.Domain.Enitites.Baskets;

namespace ECommerce.Application.Profiles
{
    internal class BasketProfile : Profile
    {

        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>().ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();
        }
    }
}
