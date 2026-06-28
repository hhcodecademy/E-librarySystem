using AutoMapper;
using E_librarySystem.BLL.DTOs;
using E_librarySystem.DAL.Entities;
namespace E_librarySystem.BLL.Mapper
{
    public class CustomProfile: Profile
    {
        public  CustomProfile()
        {
            CreateMap<Employee, EmployeeDto>().ReverseMap();
        }
    }
}
