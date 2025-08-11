using AutoMapper;
using OnlineEdu.DTO.DTOs.CourseVideoDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.API.Mapping
{
    public class CourseVideoMapping : Profile
    {
        public CourseVideoMapping()
        {
            CreateMap<CourseVideo, CreateCourseVideoDto>().ReverseMap();
            CreateMap<CourseVideo, ResultCourseVideoDto>().ReverseMap();
            CreateMap<CourseVideo, UpdateCourseVideoDto>().ReverseMap();
        }
    }
}
