using EMR.Domain.Model;
using EMR.Domain.Services;
using FakeItEasy;
using System;
using System.Collections.Generic;
using System.Text;

namespace EMR.Tests
{
    public class AppointmentSchedulaerTest
    {
        [Fact]
        public void Schedual_WhenPatientIsNotRegistered_ArgumentExceptionThrown()
        {
            // Arrange
            var patientRegistry = A.Fake<IPatientRegistry>();
            A.CallTo(() => patientRegistry.FindPatient(A<string>.Ignored)).Returns(null);
            var sut = new AppointmentScheduler(patientRegistry);

            // Act/ Asert
            Assert.Throws<ArgumentException>(() => sut.Schedule("55223455", DateTime.Now.AddDays(1)));
        }

        [Fact]
        public void Schedual_WhenPatientIsRegistered_AppointmentShouldBeCreate()
        {
            // Arrange
            var patientRegistry = A.Fake<IPatientRegistry>();
            A.CallTo(() => patientRegistry.FindPatient(A<string>.Ignored)).Returns(new Patient());
            var sut = new AppointmentScheduler(patientRegistry);

            // Act
            var result = sut.Schedule("55223455", DateTime.Now.AddDays(1));

            // Asert
            Assert.True(result > 0 );
        }
    }
}
