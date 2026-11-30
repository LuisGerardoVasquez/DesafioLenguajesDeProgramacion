using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public static class RepositorioTxt
    {
        private const char SEP = '|';
        private const string FECHA = "yyyy-MM-dd";
        private const string FECHA_HORA = "yyyy-MM-dd HH:mm";
        private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
        private static readonly string[] Archivos =
            { "medicamentos.txt", "pacientes.txt", "personal.txt", "citas.txt", "atenciones.txt" };

        public static bool Existe(string ruta)
        {
            return Archivos.All(a => File.Exists(Path.Combine(ruta, a)));
        }

        private static string Limpiar(string texto)
        {
            return (texto ?? "").Replace("|", "/").Replace("\r", " ").Replace("\n", " ");
        }

        private static IEnumerable<string[]> Leer(string ruta, string archivo, int columnas)
        {
            foreach (string linea in File.ReadAllLines(Path.Combine(ruta, archivo), Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }
                string[] campos = linea.Split(SEP);
                if (campos.Length != columnas)
                {
                    throw new FormatException("Línea con formato inválido en " + archivo + ".");
                }
                yield return campos;
            }
        }

        // GUARDAR
        public static void Guardar(string ruta, List<Paciente> pacientes, List<PersonalSalud> personal,
                                   List<Medicamento> medicamentos, List<CitaMedica> citas)
        {
            Directory.CreateDirectory(ruta);

            File.WriteAllLines(Path.Combine(ruta, "medicamentos.txt"),
                medicamentos.Select(m => string.Join("|",
                    Limpiar(m.IdMedicamento),
                    Limpiar(m.NombreComercial),
                    m.StockDisponible.ToString(Inv))),
                Encoding.UTF8);

            File.WriteAllLines(Path.Combine(ruta, "pacientes.txt"),
                pacientes.Select(p => string.Join("|",
                    Limpiar(p.IdPersona),
                    Limpiar(p.NumeroHistoriaClinica),
                    Limpiar(p.Nombre),
                    p.DniHash,
                    p.ObtenerIdentificadorSeguro(),
                    p.Telefono,
                    p.FechaNacimiento.ToString(FECHA, Inv),
                    Limpiar(p.TipoSangre))),
                Encoding.UTF8);

            File.WriteAllLines(Path.Combine(ruta, "personal.txt"),
                personal.Select(p => string.Join("|",
                    Limpiar(p.IdPersona),
                    Limpiar(p.Nombre),
                    p.DniHash,
                    p.ObtenerIdentificadorSeguro(),
                    p.Telefono,
                    Limpiar(p.ColegiaturaCMP),
                    Limpiar(p.Especialidad),
                    p.EstadoDisponibilidad.ToString())),
                Encoding.UTF8);

            File.WriteAllLines(Path.Combine(ruta, "citas.txt"),
                citas.Select(c => string.Join("|",
                    Limpiar(c.IdCita),
                    c.ObtenerModalidad(),
                    c.Paciente.IdPersona,
                    c.Medico.IdPersona,
                    c.FechaHora.ToString(FECHA_HORA, Inv),
                    Limpiar(c.Motivo),
                    c.Estado)),
                Encoding.UTF8);

            List<string> atenciones = new List<string>();
            foreach (Paciente p in pacientes)
            {
                foreach (AtencionMedica a in p.ConsultarHistorial())
                {
                    string receta = string.Join(",",
                        a.ObtenerReceta().Select(r => r.Key.IdMedicamento + ":" + r.Value.ToString(Inv)));
                    atenciones.Add(string.Join("|",
                        p.IdPersona,
                        Limpiar(a.IdAtencion),
                        a.FechaAtencion.ToString(FECHA_HORA, Inv),
                        Limpiar(a.Diagnostico),
                        Limpiar(a.Tratamiento),
                        receta));
                }
            }
            File.WriteAllLines(Path.Combine(ruta, "atenciones.txt"), atenciones, Encoding.UTF8);
        }

        public static void Cargar(string ruta, List<Paciente> pacientes, List<PersonalSalud> personal,
                                  List<Medicamento> medicamentos, List<CitaMedica> citas)
        {
            foreach (string[] f in Leer(ruta, "medicamentos.txt", 3))
            {
                medicamentos.Add(new Medicamento(f[0], f[1], int.Parse(f[2], Inv)));
            }

            foreach (string[] f in Leer(ruta, "pacientes.txt", 8))
            {
                Paciente p = new Paciente(f[0], f[2], "00000000", f[5], f[1],
                    DateTime.ParseExact(f[6], FECHA, Inv), f[7]);
                p.RestaurarDni(f[3], f[4]);
                pacientes.Add(p);
            }

            foreach (string[] f in Leer(ruta, "personal.txt", 8))
            {
                PersonalSalud ps = new PersonalSalud(f[0], f[1], "00000000", f[4], f[5], f[6]);
                ps.RestaurarDni(f[2], f[3]);
                ps.ProgramarHorario(bool.Parse(f[7]));
                personal.Add(ps);
            }

            foreach (string[] f in Leer(ruta, "citas.txt", 7))
            {
                Paciente pac = pacientes.FirstOrDefault(x => x.IdPersona == f[2]);
                PersonalSalud med = personal.FirstOrDefault(x => x.IdPersona == f[3]);
                if (pac == null || med == null)
                {
                    throw new FormatException("La cita " + f[0] + " apunta a un registro que no existe.");
                }
                CitaMedica c = CitaFactory.CrearCita(f[1], f[0], pac, med, DateTime.Now.AddDays(1), f[5]);
                c.Restaurar(DateTime.ParseExact(f[4], FECHA_HORA, Inv), f[6]);
                citas.Add(c);
            }

            foreach (string[] f in Leer(ruta, "atenciones.txt", 6))
            {
                Paciente pac = pacientes.FirstOrDefault(x => x.IdPersona == f[0]);
                if (pac == null)
                {
                    throw new FormatException("La atención " + f[1] + " apunta a un paciente que no existe.");
                }
                AtencionMedica a = new AtencionMedica(f[1], f[3], f[4],
                    DateTime.ParseExact(f[2], FECHA_HORA, Inv));

                foreach (string item in f[5].Split(new[] { ',' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] par = item.Split(':');
                    if (par.Length != 2)
                    {
                        throw new FormatException("Receta con formato inválido en la atención " + f[1] + ".");
                    }
                    Medicamento m = medicamentos.FirstOrDefault(x => x.IdMedicamento == par[0]);
                    if (m == null)
                    {
                        throw new FormatException("La receta de " + f[1] + " usa un medicamento que no existe.");
                    }
                    a.RestaurarReceta(m, int.Parse(par[1], Inv));
                }
                pac.AgregarAtencion(a);
            }
        }
    }
}