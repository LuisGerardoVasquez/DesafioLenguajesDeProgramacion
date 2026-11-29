using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public class Hospital
    {
        // ATRIBUTOS
        private string idHospital;
        private string nombre;
        private string direccion;
        // Relación de agregación entre Hospital y Personal
        private readonly List<PersonalSalud> personal;

        // CONSTRUCTOR
        public Hospital(string id, string nombre, string direccion, List<PersonalSalud> personal)
        {
            IdHospital = id;
            Nombre = nombre;
            Direccion = direccion;
            if (personal == null)
            {
                throw new ArgumentException("La lista de personal es obligatoria.");
            }
            this.personal = personal;
        }

        // PROPIEDADES
        public string IdHospital
        {
            get { return idHospital; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El id del hospital es obligatorio.");
                }
                idHospital = value.Trim();
            }
        }

        public string Nombre
        {
            get { return nombre; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre del hospital es obligatorio.");
                }
                nombre = value.Trim();
            }
        }

        public string Direccion
        {
            get { return direccion; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("La dirección es obligatoria.");
                }
                direccion = value.Trim();
            }
        }

        public IReadOnlyList<PersonalSalud> Personal
        {
            get { return personal; }
        }

        // METODOS
        public void RegistrarAtencion(Paciente paciente, AtencionMedica atencion)
        {
            if (paciente == null)
            {
                throw new ArgumentException("Seleccione un paciente.");
            }
            if (atencion == null)
            {
                throw new ArgumentException("La atención es obligatoria.");
            }
            paciente.AgregarAtencion(atencion);
        }
    }
}
