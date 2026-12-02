using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Capa de acceso a datos: guarda y carga los registros en archivos de texto (RNF-02).
    // Cada línea es un registro y los campos se separan con "|".
    // El DNI nunca se escribe en claro: solo su hash SHA-256 y los últimos 3 dígitos.
    public static class ArchivosTxt
    {
        private const char Separador = '|';
        private const string FormatoFechaHora = "yyyy-MM-dd HH:mm:ss";
        private const string FormatoFecha = "yyyy-MM-dd";

        private const string ArchivoPacientes = "pacientes.txt";
        private const string ArchivoPersonal = "personal.txt";
        private const string ArchivoMedicamentos = "medicamentos.txt";
        private const string ArchivoCitas = "citas.txt";
        private const string ArchivoAtenciones = "atenciones.txt";

        public static bool ExistenDatos(string carpeta)
        {
            return File.Exists(Path.Combine(carpeta, ArchivoPacientes));
        }

        // ---------- GUARDAR ----------
        public static void Guardar(string carpeta, IRepositorioHospital repo)
        {
            Directory.CreateDirectory(carpeta);

            Escribir(carpeta, ArchivoPacientes, repo.Pacientes.Select(p => Unir(
                p.IdPersona, p.Nombre, p.Dni, p.DniUltimosDigitos, p.Telefono,
                p.NumeroHistoriaClinica, p.FechaNacimiento.ToString(FormatoFecha, CultureInfo.InvariantCulture),
                p.TipoSangre)));

            Escribir(carpeta, ArchivoPersonal, repo.Personal.Select(p => Unir(
                p.IdPersona, p.Nombre, p.Dni, p.DniUltimosDigitos, p.Telefono,
                p.ColegiaturaCMP, p.Especialidad, p.EstadoDisponibilidad.ToString())));

            Escribir(carpeta, ArchivoMedicamentos, repo.Medicamentos.Select(m => Unir(
                m.IdMedicamento, m.NombreComercial,
                m.StockDisponible.ToString(CultureInfo.InvariantCulture))));

            Escribir(carpeta, ArchivoCitas, repo.Citas.Select(c => Unir(
                c.IdCita, c.ObtenerModalidad(), c.Paciente.IdPersona, c.Medico.IdPersona,
                c.FechaHora.ToString(FormatoFechaHora, CultureInfo.InvariantCulture),
                c.Motivo, c.Estado)));

            Escribir(carpeta, ArchivoAtenciones, repo.Pacientes.SelectMany(p => p.ConsultarHistorial().Select(a => Unir(
                p.IdPersona, a.IdAtencion, a.Diagnostico, a.Tratamiento,
                a.FechaAtencion.ToString(FormatoFechaHora, CultureInfo.InvariantCulture),
                string.Join(";", a.ObtenerReceta().Select(r =>
                    r.Key.IdMedicamento + ":" + r.Value.ToString(CultureInfo.InvariantCulture)))))));
        }

        // ---------- CARGAR ----------
        // Reemplaza el contenido de las listas del repositorio con lo guardado en los archivos.
        // Si algún archivo está dañado lanza una excepción y quien llama decide qué hacer.
        public static void Cargar(string carpeta, IRepositorioHospital repo)
        {
            repo.Pacientes.Clear();
            repo.Personal.Clear();
            repo.Medicamentos.Clear();
            repo.Citas.Clear();

            foreach (string[] c in Leer(carpeta, ArchivoPacientes, 8))
            {
                repo.Pacientes.Add(Paciente.Restaurar(c[0], c[1], c[2], c[3], c[4], c[5],
                    DateTime.ParseExact(c[6], FormatoFecha, CultureInfo.InvariantCulture), c[7]));
            }

            foreach (string[] c in Leer(carpeta, ArchivoPersonal, 8))
            {
                repo.Personal.Add(PersonalSalud.Restaurar(c[0], c[1], c[2], c[3], c[4], c[5], c[6],
                    bool.Parse(c[7])));
            }

            foreach (string[] c in Leer(carpeta, ArchivoMedicamentos, 3))
            {
                repo.Medicamentos.Add(new Medicamento(c[0], c[1], int.Parse(c[2], CultureInfo.InvariantCulture)));
            }

            foreach (string[] c in Leer(carpeta, ArchivoCitas, 7))
            {
                Paciente paciente = repo.Pacientes.FirstOrDefault(p => p.IdPersona == c[2]);
                PersonalSalud medico = repo.Personal.FirstOrDefault(p => p.IdPersona == c[3]);
                if (paciente == null || medico == null)
                {
                    throw new InvalidDataException("La cita " + c[0] + " hace referencia a un registro que no existe.");
                }
                CitaMedica cita = CitaFactory.Restaurar(c[1], c[0], paciente, medico,
                    DateTime.ParseExact(c[4], FormatoFechaHora, CultureInfo.InvariantCulture), c[5]);
                cita.RestaurarEstado(c[6]);
                repo.Citas.Add(cita);
            }

            foreach (string[] c in Leer(carpeta, ArchivoAtenciones, 6))
            {
                Paciente paciente = repo.Pacientes.FirstOrDefault(p => p.IdPersona == c[0]);
                if (paciente == null)
                {
                    throw new InvalidDataException("La atención " + c[1] + " hace referencia a un paciente que no existe.");
                }
                AtencionMedica atencion = new AtencionMedica(c[1], c[2], c[3],
                    DateTime.ParseExact(c[4], FormatoFechaHora, CultureInfo.InvariantCulture));

                foreach (string item in c[5].Split(new char[] { ';' }, StringSplitOptions.RemoveEmptyEntries))
                {
                    string[] partes = item.Split(':');
                    Medicamento medicamento = repo.Medicamentos.FirstOrDefault(m => m.IdMedicamento == partes[0]);
                    if (medicamento != null)   // si el medicamento ya no existe, se omite ese ítem de la receta
                    {
                        atencion.RestaurarReceta(medicamento, int.Parse(partes[1], CultureInfo.InvariantCulture));
                    }
                }
                paciente.AgregarAtencion(atencion);
            }
        }

        // Si los archivos están dañados, se renombra la carpeta para no perderlos ni sobrescribirlos
        public static void RespaldarCarpeta(string carpeta)
        {
            if (Directory.Exists(carpeta))
            {
                string destino = carpeta + "_danado_" + DateTime.Now.ToString("yyyyMMdd_HHmmss", CultureInfo.InvariantCulture);
                Directory.Move(carpeta, destino);
            }
        }

        // ---------- AUXILIARES ----------
        private static string Unir(params string[] campos)
        {
            return string.Join(Separador.ToString(), campos.Select(Limpiar));
        }

        // Evita que el texto escrito por el usuario rompa el formato del archivo
        private static string Limpiar(string texto)
        {
            return (texto ?? "").Replace(Separador, '/').Replace('\r', ' ').Replace('\n', ' ');
        }

        private static void Escribir(string carpeta, string archivo, IEnumerable<string> lineas)
        {
            string ruta = Path.Combine(carpeta, archivo);
            string temporal = ruta + ".tmp";
            File.WriteAllLines(temporal, lineas, new UTF8Encoding(false));
            File.Copy(temporal, ruta, true);
            File.Delete(temporal);
        }

        private static List<string[]> Leer(string carpeta, string archivo, int camposEsperados)
        {
            string ruta = Path.Combine(carpeta, archivo);
            List<string[]> registros = new List<string[]>();
            if (!File.Exists(ruta))
            {
                throw new FileNotFoundException("Falta el archivo " + archivo + ".", ruta);
            }
            foreach (string linea in File.ReadAllLines(ruta, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(linea))
                {
                    continue;
                }
                string[] campos = linea.Split(Separador);
                if (campos.Length != camposEsperados)
                {
                    throw new InvalidDataException("Línea inválida en " + archivo + ".");
                }
                registros.Add(campos);
            }
            return registros;
        }
    }
}
