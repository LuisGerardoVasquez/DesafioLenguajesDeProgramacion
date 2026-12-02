using System.Collections.Generic;
using HospitalDeLaSolidaridadDeLosOlivos;

namespace HospitalSolidaridad.Tests
{
    // Repositorio falso para las pruebas: guarda todo en memoria y no toca archivos.
    // Es posible gracias a que HospitalService depende de la interfaz IRepositorioHospital (DIP).
    public class RepositorioEnMemoria : IRepositorioHospital
    {
        public List<Paciente> Pacientes { get; private set; } = new List<Paciente>();
        public List<PersonalSalud> Personal { get; private set; } = new List<PersonalSalud>();
        public List<Medicamento> Medicamentos { get; private set; } = new List<Medicamento>();
        public List<CitaMedica> Citas { get; private set; } = new List<CitaMedica>();

        public int VecesGuardado { get; private set; }

        public void Guardar()
        {
            VecesGuardado++;
        }
    }
}
