using System;

namespace GestionEstudiantes
{
    // Definición de la clase Estudiante
    public class Estudiante
    {
        // Propiedades de la clase
        public int Id { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Direccion { get; set; }
        
        // Array para almacenar los números de teléfono
        public string[] NumerosTelefono { get; set; }

        // Constructor de la clase
        public Estudiante(int id, string nombres, string apellidos, string direccion, string[] telefonos)
        {
            Id = id;
            Nombres = nombres;
            Apellidos = apellidos;
            Direccion = direccion;
            NumerosTelefono = telefonos;
        }

        // Método para mostrar la información del estudiante
        public void MostrarInformacion()
        {
            Console.WriteLine("\n=== INFORMACIÓN DEL ESTUDIANTE ===");
            Console.WriteLine($"ID: {Id}");
            Console.WriteLine($"Nombres: {Nombres}");
            Console.WriteLine($"Apellidos: {Apellidos}");
            Console.WriteLine($"Dirección: {Direccion}");
            Console.WriteLine("Teléfonos registrados:");
            
            // Iterar a través del array de teléfonos
            for (int i = 0; i < NumerosTelefono.Length; i++)
            {
                Console.WriteLine($"  Teléfono {i + 1}: {NumerosTelefono[i]}");
            }
        }
    }
}