using EMR.Domain.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMR
{
    public class AppointmentScheduler : IAppointmentScheduler
    {
        private readonly IPatientRegistry _patientRegistry;

        public AppointmentScheduler(IPatientRegistry patientRegistry)
        {
            _patientRegistry = patientRegistry;
        }

        public int Schedule(string patientId, DateTime appointmentDate)
        {
            var patient = _patientRegistry.FindPatient(patientId);
            if (patient == null) 
                throw new ArgumentException($"Patient with ID {patientId} is not registered.");

            return Random.Shared.Next(1, 1000);
        }
    }
}
