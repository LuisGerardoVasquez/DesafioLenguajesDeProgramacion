using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Reportes (RF-07) construidos con programación funcional: funciones de orden superior de LINQ
    // (Where, Select, GroupBy, OrderBy, Sum, Aggregate) y expresiones lambda sobre las colecciones.
    public class ReporteService
    {
        private readonly IRepositorioHospital repositorio;

        public ReporteService(IRepositorioHospital repositorio)
        {
            if (repositorio == null)
            {
                throw new ArgumentNullException("repositorio");
            }
            this.repositorio = repositorio;
        }

        // Función de orden superior propia: recibe el criterio como parámetro (Func<T, bool>)
        public static List<T> Filtrar<T>(IEnumerable<T> origen, Func<T, bool> criterio)
        {
            return origen.Where(criterio).ToList();
        }

        // Cantidad de citas por estado (Pendiente, Atendida, Cancelada)
        public List<KeyValuePair<string, int>> CitasPorEstado()
        {
            return repositorio.Citas
                .GroupBy(c => c.Estado)
                .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                .OrderBy(x => x.Key)
                .ToList();
        }

        // Cantidad de citas por modalidad (Presencial, Telemedicina)
        public List<KeyValuePair<string, int>> CitasPorModalidad()
        {
            return repositorio.Citas
                .GroupBy(c => c.ObtenerModalidad())
                .Select(g => new KeyValuePair<string, int>(g.Key, g.Count()))
                .OrderBy(x => x.Key)
                .ToList();
        }

        // Pacientes con atenciones registradas, de mayor a menor cantidad
        public List<KeyValuePair<string, int>> AtencionesPorPaciente()
        {
            return repositorio.Pacientes
                .Select(p => new KeyValuePair<string, int>(p.Nombre, p.ConsultarHistorial().Count))
                .Where(x => x.Value > 0)
                .OrderByDescending(x => x.Value)
                .ThenBy(x => x.Key)
                .ToList();
        }

        // Medicamentos con stock menor o igual al umbral, del que tiene menos al que tiene más
        public List<Medicamento> MedicamentosConStockBajo(int umbral)
        {
            return Filtrar(repositorio.Medicamentos, m => m.StockDisponible <= umbral)
                .OrderBy(m => m.StockDisponible)
                .ToList();
        }

        public int StockTotal()
        {
            return repositorio.Medicamentos.Sum(m => m.StockDisponible);
        }

        // Total de unidades recetadas en todas las atenciones
        public int UnidadesRecetadas()
        {
            return repositorio.Pacientes
                .SelectMany(p => p.ConsultarHistorial())
                .SelectMany(a => a.ObtenerReceta())
                .Aggregate(0, (acumulado, item) => acumulado + item.Value);
        }

        // Texto listo para mostrar en pantalla
        public string GenerarResumen(int umbralStockBajo)
        {
            StringBuilder sb = new StringBuilder();
            string nl = Environment.NewLine;

            sb.Append("REPORTE GENERAL - HOSPITAL DE LA SOLIDARIDAD" + nl);
            sb.Append("Generado: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm") + nl + nl);

            sb.Append("CITAS (" + repositorio.Citas.Count + " en total)" + nl);
            sb.Append("  Por estado:" + nl);
            foreach (KeyValuePair<string, int> x in CitasPorEstado())
            {
                sb.Append("    " + x.Key + ": " + x.Value + nl);
            }
            sb.Append("  Por modalidad:" + nl);
            foreach (KeyValuePair<string, int> x in CitasPorModalidad())
            {
                sb.Append("    " + x.Key + ": " + x.Value + nl);
            }

            sb.Append(nl + "ATENCIONES POR PACIENTE" + nl);
            List<KeyValuePair<string, int>> atenciones = AtencionesPorPaciente();
            if (atenciones.Count == 0)
            {
                sb.Append("    Sin atenciones registradas" + nl);
            }
            foreach (KeyValuePair<string, int> x in atenciones)
            {
                sb.Append("    " + x.Key + ": " + x.Value + nl);
            }
            sb.Append("  Unidades recetadas en total: " + UnidadesRecetadas() + nl);

            sb.Append(nl + "MEDICAMENTOS" + nl);
            sb.Append("  Stock total: " + StockTotal() + " unidades" + nl);
            sb.Append("  Con stock bajo (" + umbralStockBajo + " o menos):" + nl);
            List<Medicamento> bajos = MedicamentosConStockBajo(umbralStockBajo);
            if (bajos.Count == 0)
            {
                sb.Append("    Ninguno" + nl);
            }
            foreach (Medicamento m in bajos)
            {
                sb.Append("    " + m.NombreComercial + ": " + m.StockDisponible + (m.StockDisponible == 0 ? " (AGOTADO)" : "") + nl);
            }
            return sb.ToString();
        }
    }
}
