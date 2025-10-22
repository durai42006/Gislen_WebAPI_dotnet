using AutoMapper;
using DTO;
using Practice.API;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Practice.Business.ToDoMapperProfile
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ToDoSet, ToDoDTO>()
                .ForMember(destination => destination.Status, options => options.MapFrom(source => source.IsCompleted ? "Completed" : "Pending"))
                .ReverseMap()
                .ForMember(destination => destination.Id, source => source.Ignore())
                .ForMember(destination => destination.CreatedAt, option => option.MapFrom(source => DateTime.UtcNow))
                .ForMember(destination => destination.IsCompleted, options => options.MapFrom(source => source.Status=="Completed"));


            CreateMap<UpdateDTO, ToDoSet>()
                .ForMember(destination => destination.IsCompleted, options => options.MapFrom(source => source.Status == "Completed"));

        }
    }
}
