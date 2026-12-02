using System;
using System.Collections.Generic;
using System.Linq;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Factory Method: crea el tipo de cita según la modalidad.
    // Está abierta a extensión (principio OCP): un tipo nuevo se agrega con Registrar(),
    // sin modificar el código existente ni la interfaz de usuario.
    public static class CitaFactory
    {
        private static readonly Dictionary<string, Func<string, Paciente, PersonalSalud, DateTime, string, bool, CitaMedica>> creadores
            = new Dictionary<string, Func<string, Paciente, PersonalSalud, DateTime, string, bool, CitaMedica>>();
        private static readonly List<string> orden = new List<string>();
        private static readonly object _lock = new object();

        static CitaFactory()
        {
            Registrar("Presencial", (id, p, m, f, motivo, validar) => new CitaPresencial(id, p, m, f, motivo, validar));
            Registrar("Telemedicina", (id, p, m, f, motivo, validar) => new CitaTelemedicina(id, p, m, f, motivo, validar));
        }

        public static string[] TiposValidos
        {
            get
            {
                lock (_lock)
                {
                    return orden.ToArray();
                }
            }
        }

        public static void Registrar(string tipo,
            Func<string, Paciente, PersonalSalud, DateTime, string, bool, CitaMedica> creador)
        {
            if (string.IsNullOrWhiteSpace(tipo))
            {
                throw new ArgumentException("El tipo de cita es obligatorio.");
            }
            if (creador == null)
            {
                throw new ArgumentNullException("creador");
            }
            lock (_lock)
            {
                if (creadores.ContainsKey(tipo))
                {
                    throw new ArgumentException("El tipo de cita ya está registrado.");
                }
                creadores.Add(tipo, creador);
                orden.Add(tipo);
            }
        }

        public static CitaMedica CrearCita(string tipo, string id, Paciente paciente,
                                           PersonalSalud medico, DateTime fechaHora, string motivo)
        {
            return Crear(tipo, id, paciente, medico, fechaHora, motivo, true);
        }

        // Solo se usa al cargar datos guardados: no exige que la fecha sea futura
        public static CitaMedica Restaurar(string tipo, string id, Paciente paciente,
                                           PersonalSalud medico, DateTime fechaHora, string motivo)
        {
            return Crear(tipo, id, paciente, medico, fechaHora, motivo, false);
        }

        private static CitaMedica Crear(string tipo, string id, Paciente paciente,
                                        PersonalSalud medico, DateTime fechaHora, string motivo, bool validarFecha)
        {
            Func<string, Paciente, PersonalSalud, DateTime, string, bool, CitaMedica> creador;
            lock (_lock)
            {
                if (tipo == null || !creadores.TryGetValue(tipo, out creador))
                {
                    throw new ArgumentException("El tipo de cita no es válido.");
                }
            }
            return creador(id, paciente, medico, fechaHora, motivo, validarFecha);
        }
    }
}
