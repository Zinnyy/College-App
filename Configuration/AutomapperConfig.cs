using AutoMapper;
using College_App.Data;
using College_App.Data.DTO_s;
using College_App.Models;

namespace College_App.Configuration
{
    public class AutomapperConfig : Profile
    {
        public AutomapperConfig() {
            //method 1 to map
            //CreateMap<Students, StudentDto>();
            //CreateMap<StudentDto, Students>();

            //method 2 to map
            //CreateMap<Students, StudentDto>().ReverseMap();

            //config for different property name
            // CreateMap<Students, StudentDto>().ForMember(n => n.StudentName, opt => opt.MapFrom(x => x.Name)).ReverseMap().ForMember(n => n.Name, opt => opt.MapFrom(x => x.StudentName)) ;;

            //to ignore a property name
            //CreateMap<Students, StudentDto>().ForMember(n => n.StudentName, opt => opt.Ignore()).ReverseMap();

            //if property returns as null, there should be an information instead of displaying null value
            //CreateMap<StudentDto, Students>().ReverseMap().AddTransform<string>(n => string.IsNullOrEmpty(n) ? "No Information Displayed" : n);

            //Config for different property name and property as null
            //CreateMap<Students, StudentDto>().ForMember(n => n.StudentName, opt => opt.MapFrom(x => x.Name)).ReverseMap().ForMember(n => n.Name, opt => opt.MapFrom(x => x.StudentName)).ForMember(n => n.Address, opt => opt.MapFrom(x => string.IsNullOrEmpty(x.Address) ? "No Address found" : x.Address)).ForMember(n => n.Name, opt => opt.MapFrom(x => string.IsNullOrEmpty(x.StudentName) ? "No Address found" : x.Address));
            CreateMap<Students, StudentDto>()

                .ForMember(dest => dest.StudentName,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrEmpty(src.Name)
                            ? "No Name Found"
                            : src.Name))

                .ForMember(dest => dest.Address,
                    opt => opt.MapFrom(src =>
                        string.IsNullOrEmpty(src.Address)
                            ? "No Address Found"
                            : src.Address)).ReverseMap()

                            .ForMember(dest => dest.Name, opt => opt.MapFrom(src => src.StudentName));


            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<RolePrivilege, RolePrivilegeDto>().ReverseMap();
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<User, UserReadonlyDto>().ReverseMap();
            CreateMap<Enrollment, EnrollmentReadDto>().ReverseMap();
            CreateMap<EnrollmentDto, Enrollment>().ReverseMap();
            CreateMap<CourseDto, Course>().ReverseMap();
            CreateMap<Result, ResultReadDto>().ReverseMap();
            CreateMap<ResultDto, Result>().ReverseMap ();
            CreateMap<LecturerDto, Lecturer>().ReverseMap();
            CreateMap<Schedule, ScheduleReadDto>().ReverseMap();
            CreateMap<ScheduleDto, Schedule>().ReverseMap();
            CreateMap<Payment, PaymentReadDto>().ReverseMap();
            CreateMap<PaymentDto, Payment>();
        }
    }
}
