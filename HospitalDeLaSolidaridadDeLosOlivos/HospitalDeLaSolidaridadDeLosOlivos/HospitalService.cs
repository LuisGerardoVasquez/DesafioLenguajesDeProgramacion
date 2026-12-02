using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Capa de servicio: concentra las reglas de negocio del hospital (duplicados, horarios,
    // stock, estados de las citas) y guarda los cambios. Los formularios solo llaman a este
    // servicio y muestran el resultado (principio SRP). Depende de IRepositorioHospital (principio DIP).
    public class HospitalService
    {
        private readonly IRepositorioHospital repositorio;

        public HospitalService(IRepositorioHospital repositorio)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException("repositorio");
            }
            this.repositorio = repositorio;
        }

        // ---------- PACIENTES (RF-01, RF-02) ----------
        public Paciente RegistrarPaciente(string nombre, string dni, string telefono,
                                          DateTime nacimiento, string sangre)
        {
            int n = SiguienteNumero(repositorio.Pacientes.Select(x => x.IdPersona));
            Paciente paciente = new Paciente(FormatoId("PC", n), nombre, dni, telefono,
                                             FormatoId("HC", n), nacimiento, sangre);

            if (repositorio.Pacientes.Any(x => x.Dni == paciente.Dni))
            {
                throw new ArgumentException("Ya existe un paciente con ese DNI.");
            }
            repositorio.Pacientes.Add(paciente);
            repositorio.Guardar();
            return paciente;
        }

        public void EliminarPaciente(string id)
        {
            if (repositorio.Citas.Any(c => c.Paciente.IdPersona == id && c.Estado == "Pendiente"))
            {
                throw new ArgumentException("El paciente tiene citas pendientes. Cancélelas primero.");
            }
            // se quitan también las citas ya cerradas de ese paciente para no dejar registros huérfanos
            repositorio.Citas.RemoveAll(c => c.Paciente.IdPersona == id);
            repositorio.Pacientes.RemoveAll(p => p.IdPersona == id);
            repositorio.Guardar();
        }

        public List<Paciente> BuscarPacientes(string texto)
        {
            string criterio = (texto ?? "").Trim().ToLower();
            return repositorio.Pacientes
                .Where(p => p.Nombre.ToLower().Contains(criterio)
                         || p.NumeroHistoriaClinica.ToLower().Contains(criterio))
                .OrderBy(p => p.Nombre)
                .ToList();
        }

        // ---------- PERSONAL DE SALUD (RF-04) ----------
        public PersonalSalud RegistrarPersonal(string nombre, string dni, string telefono,
                                               string cmp, string especialidad)
        {
            int n = SiguienteNumero(repositorio.Personal.Select(x => x.IdPersona));
            PersonalSalud personal = new PersonalSalud(FormatoId("PS", n), nombre, dni, telefono, cmp, especialidad);

            if (repositorio.Personal.Any(x => x.Dni == personal.Dni))
            {
                throw new ArgumentException("Ya existe personal con ese DNI.");
            }
            repositorio.Personal.Add(personal);
            repositorio.Guardar();
            return personal;
        }

        public void EliminarPersonal(string id)
        {
            if (repositorio.Citas.Any(c => c.Medico.IdPersona == id && c.Estado == "Pendiente"))
            {
                throw new ArgumentException("El profesional tiene citas pendientes. Cancélelas primero.");
            }
            repositorio.Citas.RemoveAll(c => c.Medico.IdPersona == id);
            repositorio.Personal.RemoveAll(p => p.IdPersona == id);
            repositorio.Guardar();
        }

        // ---------- MEDICAMENTOS (RF-05) ----------
        public Medicamento RegistrarMedicamento(string nombre, int stock)
        {
            int n = SiguienteNumero(repositorio.Medicamentos.Select(x => x.IdMedicamento));
            Medicamento medicamento = new Medicamento(FormatoId("MD", n), nombre, stock);

            if (repositorio.Medicamentos.Any(x => x.NombreComercial.ToLower() == medicamento.NombreComercial.ToLower()))
            {
                throw new ArgumentException("Ya existe un medicamento con el mismo nombre.");
            }
            repositorio.Medicamentos.Add(medicamento);
            repositorio.Guardar();
            return medicamento;
        }

        public void AjustarStock(string id, int cantidad)
        {
            Medicamento medicamento = repositorio.Medicamentos.FirstOrDefault(m => m.IdMedicamento == id);
            if (medicamento == null)
            {
                throw new ArgumentException("No se encontró el medicamento.");
            }
            medicamento.ActualizarStock(cantidad);   // lanza error si el stock no alcanza
            repositorio.Guardar();
        }

        public void EliminarMedicamento(string id)
        {
            repositorio.Medicamentos.RemoveAll(m => m.IdMedicamento == id);
            repositorio.Guardar();
        }

        // ---------- CITAS (RF-03) ----------
        public CitaMedica AgendarCita(string tipo, Paciente paciente, PersonalSalud medico,
                                      DateTime fechaHora, string motivo)
        {
            if (paciente == null)
            {
                throw new ArgumentException("Seleccione un paciente.");
            }
            if (medico == null)
            {
                throw new ArgumentException("Seleccione un profesional de salud.");
            }
            if (string.IsNullOrWhiteSpace(tipo))
            {
                throw new ArgumentException("Seleccione el tipo de cita.");
            }

            int n = SiguienteNumero(repositorio.Citas.Select(x => x.IdCita));
            CitaMedica cita = CitaFactory.CrearCita(tipo, FormatoId("CT", n), paciente, medico, fechaHora, motivo);

            if (ExisteChoque(medico, cita.FechaHora, cita.IdCita))
            {
                throw new ArgumentException("El profesional ya tiene una cita en ese horario.");
            }
            repositorio.Citas.Add(cita);
            repositorio.Guardar();
            return cita;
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
                throw new ArgumentException("El profesional ya tiene una cita en ese horario.");
            }
            cita.Reprogramar(nueva);
            repositorio.Guardar();
        }

        public void CancelarCita(CitaMedica cita)
        {
            if (cita == null)
            {
                throw new ArgumentException("Seleccione una cita.");
            }
            cita.CancelarCita();
            repositorio.Guardar();
        }

        // Devuelve false si la cita no estaba pendiente
        public bool ConfirmarCita(CitaMedica cita)
        {
            if (cita == null)
            {
                throw new ArgumentException("Seleccione una cita.");
            }
            bool confirmada = cita.ConfirmarCita();
            if (confirmada)
            {
                repositorio.Guardar();
            }
            return confirmada;
        }

        public bool ExisteChoque(PersonalSalud medico, DateTime fecha, string idIgnorar)
        {
            return repositorio.Citas.Any(c => c.IdCita != idIgnorar
                                           && c.Estado != "Cancelada"
                                           && c.Medico.IdPersona == medico.IdPersona
                                           && c.FechaHora == fecha);
        }

        // ---------- ATENCIONES (RF-06) ----------
        public AtencionMedica RegistrarAtencion(Paciente paciente, string diagnostico, string tratamiento)
        {
            if (paciente == null)
            {
                throw new ArgumentException("Seleccione un paciente.");
            }
            int n = SiguienteNumero(repositorio.Pacientes
                .SelectMany(p => p.ConsultarHistorial())
                .Select(a => a.IdAtencion));

            AtencionMedica atencion = new AtencionMedica(FormatoId("AT", n), diagnostico, tratamiento, DateTime.Now);
            paciente.AgregarAtencion(atencion);
            repositorio.Guardar();
            return atencion;
        }

        public void RegistrarDiagnostico(AtencionMedica atencion, string diagnostico)
        {
            if (atencion == null)
            {
                throw new ArgumentException("Seleccione una atención.");
            }
            atencion.RegistrarDiagnostico(diagnostico);
            repositorio.Guardar();
        }

        public void Recetar(AtencionMedica atencion, Medicamento medicamento, int cantidad)
        {
            if (atencion == null)
            {
                throw new ArgumentException("Seleccione una atención.");
            }
            atencion.GenerarReceta(medicamento, cantidad);   // descuenta el stock
            repositorio.Guardar();
        }

        // ---------- AUXILIARES ----------
        // Siguiente número correlativo a partir de ids con formato "XX-0001"
        private static int SiguienteNumero(IEnumerable<string> ids)
        {
            return ids.Select(i => int.Parse(i.Substring(3))).DefaultIfEmpty(0).Max() + 1;
        }

        private static string FormatoId(string prefijo, int numero)
        {
            return prefijo + "-" + numero.ToString("0000");
        }
    }
}
