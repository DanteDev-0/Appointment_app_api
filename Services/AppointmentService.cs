using Appointment_app_api.Contracts;
using Appointment_app_api.DataTransferObjects;
using Appointment_app_api.models;



namespace Appointment_app_api.Services
{
    public class AppointmentService(IRepositoryManager manager, IAnonymousNameService anonymousNameService) : IAppointmentService
    {
        private readonly IRepositoryManager _manager = manager;
        private readonly IAnonymousNameService _anonymousNameService = anonymousNameService;

        public IEnumerable<AppointmentResultDto> GetAllAppointments(bool trackChanges)
        {
            var appointments = _manager.Appointment.GetAllAppointments(trackChanges).ToList();
            var dtoList = appointments.Select(a => new AppointmentResultDto(
                a.Id,
                a.AppointmentDate,
                a.TimeSlot,
                a.AppointmentStatus,
                a.AnonymousName
            )).ToList();

            return dtoList;
        }

        public IEnumerable<AppointmentResultDto> GetAvailableAppointments(bool trackChanges)
        {
            var todayDate = DateTime.Today;
            var todayAppointments = _manager.Appointment.GetAllAppointments(trackChanges).Where(x => x.AppointmentDate.Date == todayDate).ToList();

            if (todayAppointments.Count == 0)
            {
                TimeOnly dayStarterTime = new(9, 00);
                TimeOnly dayEndTime = new(16, 30);

                while (dayStarterTime < dayEndTime)
                {
                    var newAppointment = new Appointment
                    {
                        AppointmentDate = todayDate.Date,
                        TimeSlot = dayStarterTime.ToString(),

                    };
                    _manager.Appointment.CreateAppointment(newAppointment);
                    todayAppointments.Add(newAppointment);

                    dayStarterTime = dayStarterTime.AddMinutes(30);
                    if (dayStarterTime == new TimeOnly(12, 00))
                    {
                        dayStarterTime = dayStarterTime.AddHours(1);
                        continue;
                    }
                }
                _manager.Save();

            }
            var dtoList = todayAppointments.Where(a => a.AppointmentStatus == AppointmentStatus.Available).Select(a => new AppointmentResultDto(
                a.Id,
                a.AppointmentDate,
                a.TimeSlot,
                a.AppointmentStatus,
                a.AnonymousName
            )).ToList();

            return dtoList;
        }

        public IEnumerable<AppointmentResultDto> GetPendingAppointments(bool trackChanges)
        {
            var pendingAppointments = _manager.Appointment.GetAllAppointments(trackChanges)
                .Where(a => a.AppointmentStatus == AppointmentStatus.Pending).Select(a => new AppointmentResultDto(
                a.Id,
                a.AppointmentDate,
                a.TimeSlot,
                a.AppointmentStatus,
                a.AnonymousName
            )).ToList();

            return pendingAppointments;

            //  Bu method signalR ile kullanilacak
        }

        public AppointmentResultDto GetOneAppointmentById(int id, bool trackChanges)
        {
            var appointment = _manager.Appointment.GetAppointmentById(id, trackChanges) ?? throw new Exception("msj");

            return new AppointmentResultDto(
                appointment.Id,
                appointment.AppointmentDate,
                appointment.TimeSlot,
                appointment.AppointmentStatus,
                appointment.AnonymousName
            );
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

