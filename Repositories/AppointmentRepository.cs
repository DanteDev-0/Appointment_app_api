

using Appointment_app_api.Contracts;
using Appointment_app_api.Data;
using Appointment_app_api.models;

namespace Appointment_app_api.Repositories
{
    public class AppointmentRepository(AppDbContext context) : RepositoryBase<Appointment>(context), IAppointmentRepository
    {
        public IQueryable<Appointment> GetAllAppointments(bool trackChanges) =>
            FindAll(trackChanges);

        public IQueryable<Appointment> GetAvailableAppointments(bool trackChanges) =>
            FindByCondition(a => a.AppointmentStatus == AppointmentStatus.Available, trackChanges);

        public Appointment? GetAppointmentById(int id, bool trackChanges) =>
            FindByCondition(a => a.Id == id, trackChanges).SingleOrDefault();

        public void CreateAppointment(Appointment appointment) =>
            Create(appointment);

        public void DeleteAppointment(Appointment appointment) =>
            Delete(appointment);

        public bool CheckExistAnonymousName(string anonymousName)
        {
            return FindByCondition(a =>
                a.AnonymousName == anonymousName &&
                a.AppointmentStatus != AppointmentStatus.Available,
                trackChanges: false).Any();

        }
    }
}