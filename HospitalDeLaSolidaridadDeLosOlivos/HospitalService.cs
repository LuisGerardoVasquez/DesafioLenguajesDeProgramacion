using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class HospitalService
    {
        private readonly List<Paciente> pacientes;
        private readonly List<PersonalSalud> personal;
        private readonly List<CitaMedica> citas;

        public HospitalService()
            : this(ConexionBDManager.ObtenerInstancia().Pacientes,
                   ConexionBDManager.ObtenerInstancia().Personal,
                   ConexionBDManager.ObtenerInstancia().Citas)
        { }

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
    }
}
