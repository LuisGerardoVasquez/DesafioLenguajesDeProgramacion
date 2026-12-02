using System;
using System.Collections.Generic;

namespace HospitalDeLaSolidaridadDeLosOlivos
{
    // Contrato de acceso a los datos del hospital.
    // Los servicios dependen de esta interfaz y no de una clase concreta (principio DIP),
    // por eso se pueden probar con un repositorio en memoria sin tocar archivos.
    public interface IRepositorioHospital
    {
        List<Paciente> Pacientes { get; }
        List<PersonalSalud> Personal { get; }
        List<Medicamento> Medicamentos { get; }
        List<CitaMedica> Citas { get; }

        // Guarda el estado actual de los datos
        void Guardar();
    }
}
