using Appointment_app_api.Contracts;
using Appointment_app_api.DataTransferObjects;
using Appointment_app_api.models;
using AutoMapper;
using AutoMapper.QueryableExtensions;

namespace Appointment_app_api.Services
{
    public class AppointmentService(IRepositoryManager manager, IAnonymousNameService anonymousNameService, IMapper mapper) : IAppointmentService
    {
        private readonly IRepositoryManager _manager = manager;
        private readonly IAnonymousNameService _anonymousNameService = anonymousNameService;
        private readonly IMapper _mapper = mapper;

        public IEnumerable<AppointmentResultDto> GetAllAppointments(bool trackChanges)
        {
            return _manager.Appointment.GetAllAppointments(trackChanges)
            .ProjectTo<AppointmentResultDto>(_mapper.ConfigurationProvider)
            .ToList();
        }

        public IEnumerable<AppointmentResultDto> GetAvailableAppointments(bool trackChanges)
        {
            var todayDate = DateTime.Today;
            return _manager.Appointment
                .GetAllAppointments(trackChanges)
                .Where(a => a.AppointmentDate.Date == todayDate && a.AppointmentStatus == AppointmentStatus.Available)
                .ProjectTo<AppointmentResultDto>(_mapper.ConfigurationProvider)
                .ToList();

        }

        public IEnumerable<AppointmentResultDto> GetPendingAppointments(bool trackChanges)
        {
            return _manager.Appointment.GetAllAppointments(trackChanges)
            .Where(a => a.AppointmentStatus == AppointmentStatus.Pending)
            .ProjectTo<AppointmentResultDto>(_mapper.ConfigurationProvider)
            .ToList();

            //  Bu method signalR ile kullanilacak
        }

        public AppointmentResultDto GetOneAppointmentById(int id, bool trackChanges)
        {
            var appointment = _manager.Appointment.GetAppointmentById(id, trackChanges) ?? throw new Exception($"{id} numaralı randevu sistemde bulunamadı.");

            return _mapper.Map<AppointmentResultDto>(appointment);
        }

        public (string TicketCode, string SecretCode) BookAppointment(AppointmentBookDto appointmentBookDto)
        {
            var existBook = _manager.Appointment.GetAppointmentById(appointmentBookDto.Id, true);

            if (existBook is null || existBook.AppointmentStatus != AppointmentStatus.Available)
            {
                throw new Exception("hata");
            }

            string generatedName;
            bool isNameUsed;

            do
            {
                generatedName = _anonymousNameService.GenerateAnonymousName();
                isNameUsed = _manager.Appointment.CheckExistAnonymousName(generatedName);

            } while (isNameUsed);

            existBook.AnonymousName = generatedName;
            existBook.SecretCode = _anonymousNameService.GenerateSecretCode();
            existBook.AppointmentStatus = AppointmentStatus.Pending;

            _manager.Save();

            return (existBook.AnonymousName, existBook.SecretCode);
        }

        public void ApproveAppointment(int id)
        {
            var existAppointments = _manager.Appointment.GetAppointmentById(id, true);

            if (existAppointments is null || existAppointments.AppointmentStatus != AppointmentStatus.Pending)
            {
                throw new Exception("hata");
            }

            existAppointments.AppointmentStatus = AppointmentStatus.Booked;
            _manager.Save();
        }

        public void RejectAppointment(int id)
        {
            var existingAppointment = _manager.Appointment.GetAppointmentById(id, true);
            if (existingAppointment is null || existingAppointment.AppointmentStatus != AppointmentStatus.Pending)
            {
                throw new Exception("hata");
            }

            existingAppointment.AppointmentStatus = AppointmentStatus.Available;
            existingAppointment.AnonymousName = null;
            _manager.Save();
        }

        public void CancelAppointment(AppointmentCancelDto appointmentCancel)
        {
            var cancelAppointment = _manager.Appointment.GetAppointmentById(appointmentCancel.Id, true);

            if (cancelAppointment is null || cancelAppointment.AppointmentStatus != AppointmentStatus.Pending)
            {
                throw new Exception("hata");
            }

            if (cancelAppointment.SecretCode != appointmentCancel.SecretCode)
            {
                throw new Exception("hata");
            }

            cancelAppointment.SecretCode = null;
            cancelAppointment.AnonymousName = null;
            cancelAppointment.AppointmentStatus = AppointmentStatus.Available;

            _manager.Save();

        }
    }

}

