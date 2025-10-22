using AutoMapper;
using ShopSphere.Business.DTO;
using ShopSphere.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopSphere.Business.Mapper
{
    public class MapperProfile : Profile
    {
        public MapperProfile() 
        {
            CreateMap<RegisterDTO, User>()
                .ForMember(destination => destination.Password, options => options.MapFrom(source => BCrypt.Net.BCrypt.HashPassword(source.Password)))
                .ForMember(destination => destination.CreatedAt, options => options.MapFrom(source => DateTime.UtcNow));

            CreateMap<ProductDTO, Product>();
        }
    }
}
