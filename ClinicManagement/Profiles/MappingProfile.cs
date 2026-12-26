using AutoMapper;
using ClinicManagement.DTOs.Appointments;
using ClinicManagement.DTOs.Clinics;
using ClinicManagement.DTOs.Doctors;
using ClinicManagement.DTOs.Patients;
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


            CreateMap<Patient, PatientDto>();
            CreateMap<CreatePatientDto,Patient>();
            CreateMap<UpdatePatientDto, Patient>();


            CreateMap<Appointment, AppointmentDto>()
                .ForMember(d => d.ClinicName, opt => opt.MapFrom(s => s.Doctor.Clinic.Name))
                .ForMember(d => d.DoctorName, opt => opt.MapFrom(s => s.Doctor.FullName))
                .ForMember(d => d.PatientName, opt => opt.MapFrom(s => s.Patient.FullName))
                .ForMember(d => d.StartDate, opt => opt.MapFrom(s => s.StartTime))
                .ForMember(d => d.EndtDate,opt => opt.MapFrom(s => s.EndTime));
            CreateMap<CreateAppointmentDto, Appointment>()
                .ForMember(d => d.StartTime,opt => opt.MapFrom(s => s.StartDate))
                .ForMember(d => d.EndTime, opt => opt.MapFrom(S => S.StartDate.AddMinutes(S.DurationMinutes)));
            
        }
    }
}
