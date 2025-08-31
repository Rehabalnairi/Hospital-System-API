using HospitalSystem.Models;
using HospitalSystem.Services;
using Microsoft.AspNetCore.Mvc;

namespace HospitalSystem
{
    public class Test
    {
        private readonly IPatientService _patientService;

        public Test(IPatientService patientService)
        {
            _patientService = patientService;
        }

        public void AddPatient(string patientName, int Age, Gender gender)
        {
            try
            {
                if (patientName == null)
                {
                    Console.WriteLine("enter a valid name");
                
                }
                var patient = new Patient
                {
                    PName = patientName,
                    age = Age,
                    gender = gender
                };
                _patientService.AddPatient(patient);
               
            }
            catch (Exception ex)
            {
               Console.WriteLine( ex.ToString());
            }

        }


        public List<Patient> GetAllPatients()
        {
            try
            {
                var patients = _patientService.GetAllPatients().ToList();
                return patients;
            }
            catch (Exception ex)
            {
                return new List<Patient>();

            }
        }

    }
}
