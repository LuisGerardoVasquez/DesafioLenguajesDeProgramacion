using System;
using System.IO;
using System.Linq;
using HospitalDeLaSolidaridadDeLosOlivos;
using Xunit;

namespace HospitalSolidaridad.Tests
{
    public class PruebasHospital
    {
        // Datos ficticios (no son datos reales de pacientes)
        private const string DniPrueba = "71131346";

        private static DateTime ManianaALas10()
        {
            return DateTime.Today.AddDays(1).AddHours(10);
        }

        private static Paciente NuevoPaciente(HospitalService servicio, string dni = DniPrueba)
        {
            return servicio.RegistrarPaciente("Ana Torres", dni, "910248156", new DateTime(1990, 5, 14), "O+");
        }

        private static PersonalSalud NuevoMedico(HospitalService servicio)
        {
            return servicio.RegistrarPersonal("Ricardo Medina", "41256873", "987123456", "45821", "Medicina general");
        }

        // ---------- Prueba 1 ----------
        [Fact]
        public void RegistrarPaciente_ConDatosValidos_SeRegistraYSeGuarda()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);

            Paciente paciente = NuevoPaciente(servicio);

            Assert.Single(repo.Pacientes);
            Assert.Equal("PC-0001", paciente.IdPersona);
            Assert.Equal("HC-0001", paciente.NumeroHistoriaClinica);
            Assert.True(repo.VecesGuardado > 0);
        }

        // ---------- Prueba 2 ----------
        [Fact]
        public void RegistrarPaciente_ConDniDuplicado_RechazaElRegistro()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            NuevoPaciente(servicio);

            Assert.Throws<ArgumentException>(() =>
                servicio.RegistrarPaciente("Otra Persona", DniPrueba, "999888777", new DateTime(2000, 1, 1), "A+"));

            Assert.Single(repo.Pacientes);
        }

        // ---------- Prueba 3 ----------
        [Fact]
        public void Medicamento_ConStockNegativo_RechazaLaOperacion()
        {
            Assert.Throws<ArgumentException>(() => new Medicamento("MD-0001", "Paracetamol 500 mg", -5));

            Medicamento medicamento = new Medicamento("MD-0002", "Ibuprofeno 400 mg", 10);
            Assert.Throws<ArgumentException>(() => medicamento.ActualizarStock(-11));
            Assert.Equal(10, medicamento.StockDisponible);   // el stock no cambia si la operación falla
        }

        // ---------- Prueba 4 ----------
        [Fact]
        public void AgendarCita_ConFechaPasada_RechazaLaCita()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            Paciente paciente = NuevoPaciente(servicio);
            PersonalSalud medico = NuevoMedico(servicio);

            Assert.Throws<ArgumentException>(() =>
                servicio.AgendarCita("Presencial", paciente, medico, DateTime.Today.AddDays(-1), "Control"));

            Assert.Empty(repo.Citas);
        }

        // ---------- Prueba 5 ----------
        [Fact]
        public void AgendarCita_ConMismoMedicoYHorario_RechazaElChoque()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            Paciente paciente = NuevoPaciente(servicio);
            PersonalSalud medico = NuevoMedico(servicio);

            servicio.AgendarCita("Presencial", paciente, medico, ManianaALas10(), "Control general");

            Assert.Throws<ArgumentException>(() =>
                servicio.AgendarCita("Telemedicina", paciente, medico, ManianaALas10(), "Seguimiento"));

            Assert.Single(repo.Citas);
        }

        // ---------- Prueba 6 ----------
        [Fact]
        public void Dni_NoSeGuardaEnTextoPlano()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            Paciente paciente = NuevoPaciente(new HospitalService(repo));

            Assert.NotEqual(DniPrueba, paciente.Dni);                      // se guarda el hash, no el DNI
            Assert.Equal(64, paciente.Dni.Length);                         // SHA-256 en hexadecimal
            Assert.Equal(Persona.CalcularHash(DniPrueba), paciente.Dni);
            Assert.Equal("*****346", paciente.ObtenerIdentificadorSeguro());
            Assert.DoesNotContain(DniPrueba, paciente.ObtenerIdentificadorSeguro());
        }

        // ---------- Prueba 7 ----------
        [Fact]
        public void Reportes_CalculanStockTotalYMedicamentosConStockBajo()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            servicio.RegistrarMedicamento("Paracetamol 500 mg", 100);
            servicio.RegistrarMedicamento("Salbutamol inhalador", 8);
            servicio.RegistrarMedicamento("Diclofenaco 50 mg", 0);
            ReporteService reportes = new ReporteService(repo);

            Assert.Equal(108, reportes.StockTotal());

            var bajos = reportes.MedicamentosConStockBajo(20);
            Assert.Equal(2, bajos.Count);
            Assert.Equal("Diclofenaco 50 mg", bajos[0].NombreComercial);   // el de menor stock va primero
        }

        // ---------- Prueba 8 ----------
        [Fact]
        public void Persistencia_GuardarYCargar_ConservaLosDatosYNoEscribeElDni()
        {
            string carpeta = Path.Combine(Path.GetTempPath(), "HospitalPrueba_" + Guid.NewGuid().ToString("N"));
            try
            {
                RepositorioEnMemoria origen = new RepositorioEnMemoria();
                HospitalService servicio = new HospitalService(origen);
                Paciente paciente = NuevoPaciente(servicio);
                PersonalSalud medico = NuevoMedico(servicio);
                Medicamento medicamento = servicio.RegistrarMedicamento("Paracetamol 500 mg", 50);
                servicio.AgendarCita("Telemedicina", paciente, medico, ManianaALas10(), "Control general");
                AtencionMedica atencion = servicio.RegistrarAtencion(paciente, "Rinofaringitis aguda", "Reposo");
                servicio.Recetar(atencion, medicamento, 3);

                ArchivosTxt.Guardar(carpeta, origen);

                string contenido = File.ReadAllText(Path.Combine(carpeta, "pacientes.txt"));
                Assert.DoesNotContain(DniPrueba, contenido);    // el DNI nunca se escribe en claro

                RepositorioEnMemoria destino = new RepositorioEnMemoria();
                ArchivosTxt.Cargar(carpeta, destino);

                Assert.Single(destino.Pacientes);
                Assert.Single(destino.Personal);
                Assert.Single(destino.Citas);
                Assert.Equal(paciente.Dni, destino.Pacientes[0].Dni);
                Assert.Equal("*****346", destino.Pacientes[0].ObtenerIdentificadorSeguro());
                Assert.Equal(47, destino.Medicamentos[0].StockDisponible);   // 50 menos 3 recetados
                Assert.Equal("Telemedicina", destino.Citas[0].ObtenerModalidad());
                Assert.Equal("Paracetamol 500 mg x3",
                    destino.Pacientes[0].ConsultarHistorial().Single().ResumenReceta());
            }
            finally
            {
                if (Directory.Exists(carpeta))
                {
                    Directory.Delete(carpeta, true);
                }
            }
        }

        // ---------- Prueba 9 ----------
        [Fact]
        public void CitaFactory_TipoInvalido_RechazaYTipoNuevoSeAgregaSinModificarLaFabrica()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            Paciente paciente = NuevoPaciente(servicio);
            PersonalSalud medico = NuevoMedico(servicio);

            Assert.Throws<ArgumentException>(() =>
                CitaFactory.CrearCita("Domicilio", "CT-0001", paciente, medico, ManianaALas10(), "Control"));

            // OCP: se registra un tipo nuevo sin tocar el código de CitaFactory
            CitaFactory.Registrar("Domicilio", (id, p, m, f, motivo, validar) => new CitaPresencial(id, p, m, f, motivo, validar));

            CitaMedica cita = CitaFactory.CrearCita("Domicilio", "CT-0001", paciente, medico, ManianaALas10(), "Control");
            Assert.Equal("Presencial", cita.ObtenerModalidad());
            Assert.Contains("Domicilio", CitaFactory.TiposValidos);
        }

        // ---------- Prueba 10 ----------
        [Fact]
        public void CitaAtendida_NoSePuedeCancelar_YElEstadoNoCambia()
        {
            RepositorioEnMemoria repo = new RepositorioEnMemoria();
            HospitalService servicio = new HospitalService(repo);
            Paciente paciente = NuevoPaciente(servicio);
            PersonalSalud medico = NuevoMedico(servicio);
            CitaMedica cita = servicio.AgendarCita("Presencial", paciente, medico, ManianaALas10(), "Control");

            Assert.True(servicio.ConfirmarCita(cita));
            Assert.Throws<ArgumentException>(() => servicio.CancelarCita(cita));
            Assert.Equal("Atendida", cita.Estado);
        }
    }
}
