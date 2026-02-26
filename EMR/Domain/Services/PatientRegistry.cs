using EMR.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMR.Domain.Services
{
    public class PatientRegistry : IPatientRegistry
    {
        private readonly List<Patient> _patients = new();

        public Patient FindPatient(string patientId)
        {
            return _patients.FirstOrDefault(p => p.Id == patientId);
        }
    }
}
