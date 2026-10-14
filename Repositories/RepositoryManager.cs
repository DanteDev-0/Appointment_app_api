
using Appointment_app_api.Contracts;
using Appointment_app_api.Data;

namespace Appointment_app_api.Repositories
{
    public class RepositoryManager : IRepositoryManager
    {
        private readonly AppDbContext _context;
        private readonly Lazy<IAppointmentRepository> _appointmentRepository;

        public RepositoryManager(AppDbContext context)
        {
            _context = context;
            _appointmentRepository = new Lazy<IAppointmentRepository>(() => new AppointmentRepository(_context));
        }

        public IAppointmentRepository Appointment => _appointmentRepository.Value;

        public void Save() => _context.SaveChanges();
    }
}