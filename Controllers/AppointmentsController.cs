using Appointment_app_api.Contracts;
using Appointment_app_api.DataTransferObjects;
using Microsoft.AspNetCore.Mvc;

namespace Appointment_app_api.Controllers;

[Route("api/appointments")]
[ApiController]
public class AppointmentsController(IServiceManager service) : ControllerBase
{
    private readonly IServiceManager _service = service;

    [HttpGet]
    public IActionResult GetAllAppointments()
    {
        var appointments = _service.AppointmentService.GetAllAppointments(false);
        return Ok(appointments);
    }

    [HttpGet("available")]
    public IActionResult GetAvailableAppointments()
    {
        var appointments = _service.AppointmentService.GetAvailableAppointments(false);
        return Ok(appointments);
    }

    [HttpGet("Pending")]
    public IActionResult GetPendingAppointment()
    {
        var pendingAppointments = _service.AppointmentService.GetPendingAppointments(false);
        return Ok(pendingAppointments);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetOneAppointment([FromRoute] int id)
    {
        var appointment = _service.AppointmentService.GetOneAppointmentById(id, false);
        return Ok(appointment);
    }

    [HttpPost("book")]
    public IActionResult BookAppointment([FromBody] AppointmentBookDto appointmentBookDto)
    {
        var (TicketCode, SecretCode) = _service.AppointmentService.BookAppointment(appointmentBookDto);
        return Ok(new { TicketCode, SecretCode });
    }

    [HttpPut("approve/{id}")]
    public IActionResult ApprovedAppointment(int id)
    {
        _service.AppointmentService.ApproveAppointment(id);
        return Ok("onaylandi");
    }

    [HttpPut("reject/{id}")]
    public IActionResult RejectAppointment(int id)
    {
        _service.AppointmentService.RejectAppointment(id);
        return Ok();
    }

    [HttpPut("cancel")]

    public IActionResult CancelAppointment([FromBody] AppointmentCancelDto appointmentCancelDto)
    {
        _service.AppointmentService.CancelAppointment(appointmentCancelDto);
        return Ok(new { message = "randevu bosa cikti" });
    }

}