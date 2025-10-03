using AutoMapper;
using MediasAPI.Dtos;
using MediasAPI.Models;

namespace MediasAPI.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // User ↔ UserDTO
            CreateMap<User, UserDTO>().ReverseMap();

            // Course ↔ CourseDTO
            CreateMap<Course, CourseDTO>().ReverseMap();

            // Projection ↔ ProjectionDTO
            CreateMap<Projection, ProjectionDTO>()
                .ForMember(dest => dest.Assessment, opt => opt.MapFrom(src => src.Assessments))
                .ForMember(dest => dest.CourseName, opt => opt.MapFrom(src => src.Course.Name));


            // Assessment ↔ AssessmentDTO
            CreateMap<Assessment, AssessmentDTO>().ReverseMap();
        }
    }
}
