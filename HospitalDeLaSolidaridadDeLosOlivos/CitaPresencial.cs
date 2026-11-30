using System;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class CitaPresencial : CitaMedica
    {
        public CitaPresencial(string id, Paciente paciente, PersonalSalud medico,
                              DateTime fechaHora, string motivo)
            : base(id, paciente, medico, fechaHora, motivo)
        {
        }

        public override string ObtenerModalidad()
        {
            return "Presencial";
        }
    }
}
