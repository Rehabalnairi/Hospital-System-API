using HospitalSystem.Models;

namespace HospitalSystem.Repositories
{
    public interface IPatientRepo
    {
        void AddPatient(Patient patient);
        IEnumerable<Patient> GetAllPatients();

         Patient? GetById(int id);
         bool UpdatePatient(int id, Patient updated);
        bool DeletePatient(int id);
    }
}