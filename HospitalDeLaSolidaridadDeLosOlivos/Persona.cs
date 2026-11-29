using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.Remoting;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public abstract class Persona
    {
        // ATRIBUTOS
        protected string idPersona;
        protected string nombreCompleto;
        protected string dniProtegido;
        protected string telefono;
        private const string SAL = "HospitalSolidaridad2026";
        private string dniEnmascarado;
        
        // CONSTRUCTOR
        protected Persona(string id, string nombre, string dni, string telefono)
        {
            IdPersona = id;
            Nombre = nombre;
            Dni = dni;
            Telefono = telefono;
        }

        // PROPIEDADES
        public string IdPersona
        {
            get { return idPersona; }
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El id es obligatorio.");
                }
                idPersona = value.Trim();
            }
        }
        public string Nombre
        {
            get { return nombreCompleto; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El nombre es obligatorio.");
                }
                nombreCompleto = value.Trim();
            }
        }

        public string Dni
        {
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El DNI es obligatorio.");
                }
                string limpio = value.Trim();

                if (limpio.Length != 8 || !limpio.All(char.IsDigit))
                {
                    throw new ArgumentException("El DNI debe tener 8 dígitos numéricos.");
                }

                dniProtegido = CalcularHash(limpio);
                dniEnmascarado = "*****" + limpio.Substring(5);
            }
        }

        public string DniHash { get { return dniProtegido; } }

        public string Telefono
        {
            get { return telefono; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("El teléfono es obligatorio.");
                }

                string limpio = value.Trim();

                if (limpio.Length != 9 || !limpio.All(char.IsDigit))
                {
                    throw new ArgumentException("El teléfono debe tener 9 dígitos numéricos.");
                }

                telefono = limpio;
            }
        }

        // METODOS

        public virtual bool ValidarDatos()
        {
            return !string.IsNullOrWhiteSpace(idPersona)
                && !string.IsNullOrWhiteSpace(nombreCompleto)
                && !string.IsNullOrWhiteSpace(dniProtegido)
                && !string.IsNullOrWhiteSpace(telefono);
        }
        public abstract string ObtenerTipo();

        public static string CalcularHash(string dni)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(SAL + dni));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        public bool CoincideDni(string dni)
        {
            return !string.IsNullOrWhiteSpace(dni) && dniProtegido == CalcularHash(dni.Trim());
        }

        public string ObtenerIdentificadorSeguro() { return dniEnmascarado; }

        internal void RestaurarDni(string hash, string mascara)
        {
            if (string.IsNullOrWhiteSpace(hash) || hash.Length != 64)
            {
                throw new ArgumentException("El DNI protegido no es válido.");
            }
            dniProtegido = hash;
            dniEnmascarado = mascara;
        }
    }
}
