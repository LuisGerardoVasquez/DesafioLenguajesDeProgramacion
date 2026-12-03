using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    public abstract class Persona
    {
        // ATRIBUTOS
        protected string idPersona;
        protected string nombreCompleto;
        protected string dniProtegido;
        protected string telefono;
        protected string dniUltimos;   // últimos 3 dígitos, solo para mostrar el DNI enmascarado

        // Sal fija de la aplicación para el hash del DNI (Ley N.° 29733: no se guarda el DNI en texto plano)
        private const string SalDni = "HSLO-2026-";
        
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
            get { return dniProtegido; }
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

                dniProtegido = CalcularHash(limpio);   // se guarda solo el hash SHA-256
                dniUltimos = limpio.Substring(5);
            }
        }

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
        public string ObtenerIdentificadorSeguro()
        {
            return "*****" + dniUltimos;
        }

        public virtual bool ValidarDatos()
        {
            return !string.IsNullOrWhiteSpace(idPersona)
                && !string.IsNullOrWhiteSpace(nombreCompleto)
                && !string.IsNullOrWhiteSpace(dniProtegido)
                && !string.IsNullOrWhiteSpace(telefono);
        }
        public string DniUltimosDigitos
        {
            get { return dniUltimos; }
        }

        // Calcula el hash SHA-256 (con sal) de un DNI. Devuelve 64 caracteres hexadecimales.
        public static string CalcularHash(string dni)
        {
            using (SHA256 sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(SalDni + dni));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in bytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        // Solo se usa al cargar datos guardados: restaura el hash sin volver a pedir el DNI
        internal void RestaurarDniProtegido(string hash, string ultimos)
        {
            if (string.IsNullOrWhiteSpace(hash) || hash.Length != 64)
            {
                throw new ArgumentException("El DNI protegido guardado no es válido.");
            }
            if (string.IsNullOrWhiteSpace(ultimos) || ultimos.Length != 3)
            {
                throw new ArgumentException("Los últimos dígitos del DNI guardados no son válidos.");
            }
            dniProtegido = hash;
            dniUltimos = ultimos;
        }

        public abstract string ObtenerTipo();
    }
}
