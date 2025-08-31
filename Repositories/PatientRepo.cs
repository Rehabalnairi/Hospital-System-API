using HospitalSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace HospitalSystem.Repositories
{
    public class PatientRepo : IPatientRepo
    {
        private readonly ApplicationDbContext _context;

        public PatientRepo(ApplicationDbContext context)
        {
            _context = context;
        }

        //Add patirnt 
        public void AddPatient(Patient patient)
        {
            _context.Patients.Add(patient);
            _context.SaveChanges();
        }

        //Get All Patients
        public IEnumerable<Patient> GetAllPatients()
        {
            return _context.Patients.Include(p => p.Appoinments).ToList();
        }



        // Get by id
        public Patient? GetById(int id)
        {
            return _context.Patients
                .Include(p => p.Appoinments)
                .FirstOrDefault(p => p.PID == id);
        }

    
        public bool UpdatePatient(int id, Patient updated)
        {
            if (updated == null ) return false;

            var existing = _context.Patients.FirstOrDefault(p => p.PID == id);
            if (existing == null) return false;
            updated.PID = id;
            // Copy values
            _context.Entry(existing).CurrentValues.SetValues(updated);

            _context.SaveChanges();
            return true;
        }

        public bool DeletePatient(int id)
        {
            var toRemove = _context.Patients.FirstOrDefault(p => p.PID == id);
            if (toRemove == null) return false;

            _context.Patients.Remove(toRemove);
            return _context.SaveChanges() > 0;
        }

    }
}
