using AutoMapper;
using Microservices.Backend.CouponAPI.Models;
using Microservices.Backend.CouponAPI.Models.Dto;

namespace Microservices.Backend.CouponAPI
{
    public class MapperConfig : Profile
    {
        public MapperConfig()
        {
            CreateMap<Coupon, CouponDto>().ReverseMap(); 
        }
    }
}
