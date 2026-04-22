using historia_usuario_4.Domain;

namespace historia_usuario_4.Services;

public interface IAttendable
{
    public Consultation Attend(int petId, string visitReason, string treatment);
}