# Sistema de Gestión – Hospital de la Solidaridad de Los Olivos

Aplicación de escritorio (C#, Windows Forms, .NET Framework 4.7.2) para gestionar pacientes,
personal de salud, citas médicas, atenciones y medicamentos. Proyecto del curso Lenguajes de
Programación (UAIN1288P), UPN 2026-2. Todos los datos de prueba son ficticios.

## Estructura
- `Persona`, `Paciente`, `PersonalSalud`, `CitaMedica`, `AtencionMedica`, `Medicamento`: dominio (POO).
- `HospitalService`: reglas de negocio (SRP). Depende de `IRepositorioHospital` (DIP).
- `ReporteService`: reportes con LINQ y lambdas (programación funcional).
- `ConexionBDManager` (Singleton) y `ArchivosTxt`: acceso a datos y guardado en archivos txt.
- `CitaFactory`: Factory Method abierto a extensión (OCP).
- `cu*.cs` y `Form1.cs`: interfaz (programación orientada a eventos).
- `HospitalSolidaridad.Tests`: pruebas automatizadas con xUnit.

## Cómo ejecutar
1. Abrir `HospitalDeLaSolidaridadDeLosOlivos.slnx` en Visual Studio.
2. Ejecutar con F5. Los datos se guardan en la carpeta `Datos` junto al .exe.
3. Pruebas: menú Prueba > Ejecutar todas las pruebas.
