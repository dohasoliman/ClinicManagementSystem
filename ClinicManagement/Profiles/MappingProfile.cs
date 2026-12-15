using AutoMapper;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.Entities;

namespace ClinicManagement.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();


            CreateMap<Doctor, DoctorDto>()
                .ForMember(D => D.Title, opt => opt.MapFrom(S => S.Title.ToString()))
                .ForMember(D => D.ClinicName,opt => opt.MapFrom(S => S.Clinic.Name));
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();



        }
    }
}
