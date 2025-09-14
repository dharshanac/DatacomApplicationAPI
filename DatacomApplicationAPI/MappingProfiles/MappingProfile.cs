using AutoMapper;
using DatacomApplicationAPI.DTOs;
using DatacomApplicationAPI.Entities;
using Microsoft.Extensions.Options;

namespace DatacomApplicationAPI.MappingProfiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile() {

            CreateMap<JobApplication, JobApplicationDTO>();

            CreateMap<CreateJobApplicationDTO, JobApplication>()
                .ForMember(dest => dest.DateApplied, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Status, opt => opt.MapFrom(src => "Applied"));

            CreateMap<JobApplicationDTO, JobApplication>()
                .ForMember(dest => dest.DateApplied, opt => opt.Ignore());
        }
    }
}
