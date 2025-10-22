using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ToDoApp_V2.API;
using ToDoApp_V2.Business.DTO;

namespace ToDoApp_V2.Business.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ToDo, ToDoDTO>()
                .ForMember(destination => destination.Status, options => options.MapFrom(source => source.IsCompleted==true ? "Completed" : "Pending"))
                .ReverseMap()
                .ForMember(destination => destination.ToDoId, source => source.Ignore())
                .ForMember(destination => destination.CreatedAt, option => option.MapFrom(source => DateTime.UtcNow))
                .ForMember(destination => destination.IsCompleted, options => options.MapFrom(source => source.Status == "Completed"));


            CreateMap<UpdateDTO, ToDo>()
                .ForMember(destination => destination.IsCompleted, options => options.MapFrom(source => source.Status == "Completed"));

        }
    }
}
