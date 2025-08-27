using AutoMapper;
using PizzaStoreApi.DTOs.Topping;
using PizzaStoreApi.DTOs.Pizza;
using PizzaStoreApi.Models;

namespace PizzaStoreApi.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Topping, ToppingReadDto>();
            CreateMap<ToppingCreateDto, Topping>();
            CreateMap<ToppingUpdateDto, Topping>();

            CreateMap<Pizza, PizzaReadDto>()
                .ForMember(dest => dest.Toppings, opt =>
                    opt.MapFrom(src => src.PizzaToppings.Select(pt => pt.Topping.Name)));
            CreateMap<PizzaCreateDto, Pizza>();
            CreateMap<PizzaUpdateDto, Pizza>();
        }
    }
}
