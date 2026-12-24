using C48_API_Project_G02.DTOS.doctors;
using AutoMapper;
using C48_API_Project_G01.DTOS.clinics;
using C48_API_Project_G02.Contexts;
using C48_API_Project_G02.Entities;

namespace C48_API_Project_G02.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            CreateMap<Clinic, ClinicDto>();
            CreateMap<CreateClinicDto, Clinic>();
            CreateMap<UpdateClinicDto, Clinic>();
            //CreateMap<UpdateClinicStatusDto, Clinic>();
            CreateMap<Doctor, DoctorDto>();
            CreateMap<CreateDoctorDto, Doctor>();
            CreateMap<UpdateDoctorDto, Doctor>();
        }

    }
}
