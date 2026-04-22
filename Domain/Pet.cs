namespace historia_usuario_4.Domain;

public class Pet
{
    public int Id { get; set; }
    public int IdOwner { get; set; }
    public Owner Owner { get; set; } = null!;
    public List<Consultation> Consultations { get; set; } = [];
    public string Name { get; set; } = string.Empty;
}