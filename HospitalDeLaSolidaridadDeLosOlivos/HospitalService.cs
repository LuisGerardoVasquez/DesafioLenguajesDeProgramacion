using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class HospitalService
    {
        private readonly List<Paciente> pacientes;
        private readonly List<PersonalSalud> personal;
        private readonly List<Medicamento> medicamentos;
        private readonly List<CitaMedica> citas;
        public const int STOCK_BAJO = 10;

        public HospitalService()
            : this(ConexionBDManager.ObtenerInstancia().Pacientes,
                   ConexionBDManager.ObtenerInstancia().Personal,
                   ConexionBDManager.ObtenerInstancia().Medicamentos,
                   ConexionBDManager.ObtenerInstancia().Citas)
        { }

        public HospitalService(List<Paciente> pacientes, List<PersonalSalud> personal,
                               List<Medicamento> medicamentos, List<CitaMedica> citas)
        {
            this.pacientes = pacientes;
            this.personal = personal;
            this.medicamentos = medicamentos;
            this.citas = citas;
        }

        public HospitalService(
            List<Paciente> pacientes,
            List<PersonalSalud> personal,
            List<CitaMedica> citas)
        {
            this.pacientes = pacientes;
            this.personal = personal;
            this.citas = citas;
        }

        public IReadOnlyList<Paciente> Pacientes
        {
            get { return pacientes; }
        }

        // PACIENTES
        public void RegistrarPaciente(Paciente nuevo)
        {
            if (nuevo == null)
            {
                throw new ArgumentException("El paciente es obligatorio.");
            }
            nuevo.RegistrarDatos();

            if (pacientes.Any(p => p.IdPersona == nuevo.IdPersona
                                || p.DniHash == nuevo.DniHash
                                || p.NumeroHistoriaClinica == nuevo.NumeroHistoriaClinica))
            {
                throw new InvalidOperationException(
                    "Ya existe un paciente con ese DNI, id o historia clínica.");
            }
            pacientes.Add(nuevo);
        }

        public List<Paciente> BuscarPacientes(string criterio)
        {
            if (string.IsNullOrWhiteSpace(criterio))
            {
                return pacientes.OrderBy(p => p.IdPersona).ToList();
            }

            string t = criterio.Trim().ToLower();
            return pacientes
                .Where(p => p.Nombre.ToLower().Contains(t)
                         || p.NumeroHistoriaClinica.ToLower().Contains(t)
                         || p.IdPersona.ToLower().Contains(t)
                         || p.CoincideDni(t))
                .OrderBy(p => p.IdPersona)
                .ToList();
        }

        public void EliminarPaciente(string id)
        {
            Paciente p = pacientes.FirstOrDefault(x => x.IdPersona == id);
            if (p == null)
            {
                throw new InvalidOperationException("No se encontró el paciente.");
            }
            if (p.ConsultarHistorial().Count > 0)
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un paciente con atenciones registradas, la historia clínica debe conservarse.");
            }
            if (citas.Any(c => c.Paciente.IdPersona == id))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un paciente que tiene citas registradas.");
            }
            pacientes.Remove(p);
        }

        private int SiguienteNumeroPaciente()
        {
            return pacientes.Count == 0 ? 1 : pacientes.Max(x => int.Parse(x.IdPersona.Substring(3))) + 1;
        }

        public string SiguienteIdPaciente()
        {
            return $"PC-{SiguienteNumeroPaciente():0000}";
        }

        public string SiguienteHistoriaClinica()
        {
            return $"HC-{SiguienteNumeroPaciente():0000}";
        }

        // PERSONAL
        public void RegistrarPersonal(PersonalSalud nuevo)
        {
            if (nuevo == null)
            {
                throw new ArgumentException("El profesional es obligatorio.");
            }
            if (personal.Any(p => p.IdPersona == nuevo.IdPersona
                               || p.DniHash == nuevo.DniHash
                               || p.ColegiaturaCMP == nuevo.ColegiaturaCMP))
            {
                throw new InvalidOperationException(
                    "Ya existe personal con ese DNI, id o colegiatura.");
            }
            personal.Add(nuevo);
        }

        public void EliminarPersonal(string id)
        {
            PersonalSalud p = personal.FirstOrDefault(x => x.IdPersona == id);
            if (p == null)
            {
                throw new InvalidOperationException("No se encontró el profesional.");
            }
            if (citas.Any(c => c.Medico.IdPersona == id))
            {
                throw new InvalidOperationException(
                    "No se puede eliminar un profesional que tiene citas registradas.");
            }
            personal.Remove(p);
        }

        // CITAS
        public bool ExisteChoque(PersonalSalud medico, DateTime fecha, string idIgnorar)
        {
            return citas.Any(c => c.IdCita != idIgnorar
                               && c.Estado != "Cancelada"
                               && c.Medico.IdPersona == medico.IdPersona
                               && c.FechaHora == fecha);
        }

        public void RegistrarCita(CitaMedica cita)
        {
            if (cita == null)
            {
                throw new ArgumentException("La cita es obligatoria.");
            }
            if (!pacientes.Contains(cita.Paciente))
            {
                throw new InvalidOperationException("El paciente seleccionado no existe.");
            }
            if (!personal.Contains(cita.Medico))
            {
                throw new InvalidOperationException("El profesional seleccionado no existe.");
            }
            if (ExisteChoque(cita.Medico, cita.FechaHora, cita.IdCita))
            {
                throw new InvalidOperationException(
                    "El profesional ya tiene una cita en ese horario.");
            }
            citas.Add(cita);
        }

        public void ReprogramarCita(CitaMedica cita, DateTime nuevaFecha)
        {
            if (cita == null)
            {
                throw new ArgumentException("Seleccione una cita.");
            }
            DateTime nueva = CitaMedica.NormalizarFecha(nuevaFecha);
            if (ExisteChoque(cita.Medico, nueva, cita.IdCita))
            {
                throw new InvalidOperationException(
                    "El profesional ya tiene una cita en ese horario.");
            }
            cita.Reprogramar(nueva);
        }

        // REPORTES
        public string ReporteCitas()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("CITAS POR ESTADO");
            foreach (string estado in new[] { "Pendiente", "Atendida", "Cancelada" })
            {
                sb.AppendLine("  " + estado.PadRight(12) + citas.Count(c => c.Estado == estado));
            }
            sb.AppendLine("  " + "Total".PadRight(12) + citas.Count);
            sb.AppendLine();

            sb.AppendLine("CITAS PENDIENTES (por fecha)");
            List<CitaMedica> pendientes = citas
                .Where(c => c.Estado == "Pendiente")
                .OrderBy(c => c.FechaHora)
                .ToList();
            if (pendientes.Count == 0)
            {
                sb.AppendLine("  No hay citas pendientes.");
            }
            foreach (CitaMedica c in pendientes)
            {
                sb.AppendLine("  " + c.FechaHora.ToString("dd/MM/yyyy HH:mm") + "  "
                              + c.Paciente.Nombre + " con " + c.Medico.Nombre
                              + " (" + c.ObtenerModalidad() + ")");
            }
            return sb.ToString();
        }

        public string ReporteAtenciones()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("ATENCIONES REGISTRADAS (más recientes primero)");

            var atenciones = pacientes
                .SelectMany(p => p.ConsultarHistorial().Select(a => new { Paciente = p, Atencion = a }))
                .OrderByDescending(x => x.Atencion.FechaAtencion)
                .ToList();

            if (atenciones.Count == 0)
            {
                sb.AppendLine("  No hay atenciones registradas.");
            }
            foreach (var x in atenciones)
            {
                sb.AppendLine("  " + x.Atencion.FechaAtencion.ToString("dd/MM/yyyy") + "  "
                              + x.Paciente.Nombre + " - " + x.Atencion.Diagnostico
                              + " (" + x.Atencion.ResumenReceta() + ")");
            }
            sb.AppendLine("  " + "Total".PadRight(12) + atenciones.Count);
            return sb.ToString();
        }

        public string ReporteMedicamentos()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("DISPONIBILIDAD DE MEDICAMENTOS");
            foreach (Medicamento m in medicamentos.OrderBy(x => x.NombreComercial))
            {
                string estado = !m.VerificarDisponibilidad() ? "AGOTADO"
                              : m.StockDisponible <= STOCK_BAJO ? "STOCK BAJO"
                              : "Disponible";
                sb.AppendLine("  " + m.NombreComercial.PadRight(26)
                              + m.StockDisponible.ToString().PadLeft(5) + "   " + estado);
            }
            sb.AppendLine();
            sb.AppendLine("  Agotados    " + medicamentos.Count(m => !m.VerificarDisponibilidad()));
            sb.AppendLine("  Stock bajo  " + medicamentos.Count(m => m.VerificarDisponibilidad()
                                                                 && m.StockDisponible <= STOCK_BAJO));
            return sb.ToString();
        }

        public string GenerarReporte()
        {
            return ReporteCitas() + Environment.NewLine
                 + ReporteAtenciones() + Environment.NewLine
                 + ReporteMedicamentos();
        }
    }
}
