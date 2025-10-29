using AutoMapper;
using TaskManagementAPI.DTOs;
using TaskManagementAPI.Models;

namespace TaskManagementAPI.Mapping_profile
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<UserTask, UserTaskDto>().ReverseMap();
            CreateMap<UserTask, UserTaskResponseDto>();
        }

    }
}
