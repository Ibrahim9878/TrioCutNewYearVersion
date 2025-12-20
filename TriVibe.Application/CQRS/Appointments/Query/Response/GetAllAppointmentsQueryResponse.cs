namespace TriVibe.Application.CQRS.Appointments.Query.Response;

public class GetAllAppointmentsQueryResponse
{
    public Guid Id { get; set; }
    public string BarberEmail { get; set; }
    public string CustomerEmail { get; set; }
    public string ServiceName { get; set; }
}
