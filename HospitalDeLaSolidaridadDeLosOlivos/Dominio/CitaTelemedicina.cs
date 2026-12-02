using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class CitaTelemedicina : CitaMedica
    {
        public CitaTelemedicina(string id, Paciente paciente, PersonalSalud medico,
                              DateTime fechaHora, string motivo)
            : base(id, paciente, medico, fechaHora, motivo)
        {
        }

        public CitaTelemedicina(string id, Paciente paciente, PersonalSalud medico,
                              DateTime fechaHora, string motivo, bool validarFecha)
            : base(id, paciente, medico, fechaHora, motivo, validarFecha)
        {
        }

        public override string ObtenerModalidad()
        {
            return "Telemedicina";
        }
    }
}
