using System;
using System.Collections.Generic;
using System.Text;

namespace EMR.Domain.Model
{
    public class Appointment
    {
        public int Id { get; set; }
        public string PatientId { get; set; }
        public DateTime AppointmentDate { get; set; }
        public Enums Status { get; set; }
    }
}
