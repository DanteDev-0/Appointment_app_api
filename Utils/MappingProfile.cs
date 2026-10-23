using Appointment_app_api.DataTransferObjects;
using Appointment_app_api.models;
using AutoMapper;

namespace Appointment_app_api.Utils
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Appointment, AppointmentResultDto>();
        }
    }
}