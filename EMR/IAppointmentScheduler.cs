using System;
using System.Collections.Generic;
using System.Text;

namespace EMR
{
    public interface IAppointmentScheduler
    {
        int Schedule(string patientId, DateTime appointmentDate);
    }
}
