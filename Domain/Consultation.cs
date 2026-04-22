namespace historia_usuario_4.Domain;

public class Consultation
{
    public int Id { get; set; }
    public int IdPet { get; set; }
    public Pet Pet { get; set; } = null!;
    public string VisitReason { get; set; } = string.Empty;
    public string Treatment { get; set; } = string.Empty;
    public DateTime Date { get; set; } = DateTime.Now;
}