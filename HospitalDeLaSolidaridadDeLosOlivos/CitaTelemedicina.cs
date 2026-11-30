using System;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class CitaTelemedicina : CitaMedica
    {
        public CitaTelemedicina(string id, Paciente paciente, PersonalSalud medico,
                              DateTime fechaHora, string motivo)
            : base(id, paciente, medico, fechaHora, motivo)
        {
        }

        public override string ObtenerModalidad()
        {
            return "Telemedicina";
        }
    }
}
