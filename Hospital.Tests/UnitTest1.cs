using System;
using System.Collections.Generic;
using HospitalDeLaSolidaridadDeLosOlivos;
using Xunit;

namespace HospitalSolidaridad.Tests
{
    public class HospitalServiceTests
    {
        private static HospitalService NuevoServicio()
        {
            return new HospitalService(new List<Paciente>(), new List<PersonalSalud>(),
                                       new List<Medicamento>(), new List<CitaMedica>());
        }

        private static Paciente NuevoPaciente(string id, string dni, string historia)
        {
            return new Paciente(id, "Paciente de prueba", dni, "987654321",
                                historia, new DateTime(2000, 5, 10), "O+");
        }

        [Fact]
        public void RegistrarPaciente_DebeAgregarPacienteValido()
        {
            var service = NuevoServicio();

            service.RegistrarPaciente(NuevoPaciente("PC-0010", "12345678", "HC-0010"));

            Assert.Single(service.Pacientes);
            Assert.Equal("HC-0010", service.Pacientes[0].NumeroHistoriaClinica);
        }

        [Fact]
        public void RegistrarPaciente_DebeRechazarDuplicados()
        {
            var service = NuevoServicio();
            service.RegistrarPaciente(NuevoPaciente("PC-0010", "12345678", "HC-0010"));

            var duplicado = NuevoPaciente("PC-0011", "12345678", "HC-0011");

            Assert.Throws<InvalidOperationException>(
                () => service.RegistrarPaciente(duplicado));
        }

        [Fact]
        public void Medicamento_NoDebeAceptarStockNegativo()
        {
            Assert.Throws<ArgumentException>(
                () => new Medicamento("MD-0020", "Medicamento de prueba", -1));
        }

        [Fact]
        public void Cita_DebeRechazarFechaPasada()
        {
            var paciente = NuevoPaciente("PC-0010", "12345678", "HC-0010");
            var medico = new PersonalSalud("PS-0010", "Médico de prueba", "87654321",
                                           "912345678", "45821", "Medicina general");

            Assert.Throws<ArgumentException>(
                () => CitaFactory.CrearCita("Presencial", "CT-0010", paciente, medico,
                                            DateTime.Now.AddDays(-1), "Consulta de prueba"));
        }
    }
}