using EMR.Domain.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMR.Domain.Services
{
    public interface IPatientRegistry
    {
        Patient FindPatient(string patientId);
    }
}
