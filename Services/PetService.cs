using historia_usuario_4.Data;
using historia_usuario_4.Domain;

namespace historia_usuario_4.Services;

public class PetService : IAttendable
{
    private readonly MySqlDbContext _context;
    public PetService(MySqlDbContext context)
    {
        _context = context;
    }
    public IEnumerable<Owner> GetAll()
    {
        var all = _context.Owners.ToList();
        return all;
    }

    public Pet GetOne(int id)
    {
        return _context.Pets.FirstOrDefault(pet => pet.Id == id);
    }
    
    public Consultation Attend(int petId, string visitReason, string treatment)
    {
        Consultation newConsultation = new Consultation()
        {
            IdPet = petId,
            Pet = _context.Pets.FirstOrDefault(p => p.Id == petId),
            VisitReason = visitReason,
            Treatment = treatment,
        };
        _context.Consultations.Add(newConsultation);
        _context.SaveChanges();
        return newConsultation;
    }
}