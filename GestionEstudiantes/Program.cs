using System;

namespace GestionEstudiantes
{
    class Program
    {
        // Array para almacenar múltiples estudiantes
        static Estudiante?[] listaEstudiantes = new Estudiante?[100]; 
        static int contadorEstudiantes = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("====================================");
            Console.WriteLine(" SISTEMA DE GESTIÓN DE ESTUDIANTES ");
            Console.WriteLine("====================================");

            bool continuar = true;

            while (continuar)
            {
                MostrarMenu();
                string? opcion = Console.ReadLine(); 

                switch (opcion)
                {
                    case "1":
                        RegistrarEstudiante();
                        break;
                    case "2":
                        MostrarTodosEstudiantes();
                        break;
                    case "3":
                        BuscarEstudiantePorId();
                        break;
                    case "4":
                        Console.WriteLine("\n¡Gracias por usar el sistema!");
                        continuar = false;
                        break;
                    default:
                        Console.WriteLine("\nOpción no válida. Intente nuevamente.");
                        break;
                }
            }
        }

        // Método para mostrar el menú principal
        static void MostrarMenu()
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("1. Registrar nuevo estudiante");
            Console.WriteLine("2. Mostrar todos los estudiantes");
            Console.WriteLine("3. Buscar estudiante por ID");
            Console.WriteLine("4. Salir");
            Console.Write("Seleccione una opción: ");
        }

        // Método para registrar un nuevo estudiante
        static void RegistrarEstudiante()
        {
            Console.WriteLine("\n--- REGISTRO DE NUEVO ESTUDIANTE ---");

            try
            {
                // Solicitar datos del estudiante
                Console.Write("ID del estudiante: ");
                string? idInput = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(idInput))
                {
                    Console.WriteLine("\n✗ Error: El ID no puede estar vacío.");
                    return;
                }
                
                int id = int.Parse(idInput);

                Console.Write("Nombres: ");
                string? nombres = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(nombres))
                {
                    Console.WriteLine("\n✗ Error: Los nombres no pueden estar vacíos.");
                    return;
                }

                Console.Write("Apellidos: ");
                string? apellidos = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(apellidos))
                {
                    Console.WriteLine("\n✗ Error: Los apellidos no pueden estar vacíos.");
                    return;
                }

                Console.Write("Dirección: ");
                string? direccion = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(direccion))
                {
                    Console.WriteLine("\n✗ Error: La dirección no puede estar vacía.");
                    return;
                }

                // Crear array para los 3 números de teléfono
                string[] telefonos = new string[3];

                Console.WriteLine("\nIngrese los 3 números de teléfono:");
                for (int i = 0; i < 3; i++)
                {
                    Console.Write($"Teléfono {i + 1}: ");
                    string? telefono = Console.ReadLine();
                    telefonos[i] = telefono ?? ""; // Si es nulo, asignar cadena vacía
                }

                // Crear nuevo objeto Estudiante
                Estudiante nuevoEstudiante = new Estudiante(id, nombres, apellidos, direccion, telefonos);

                // Agregar al array de estudiantes
                listaEstudiantes[contadorEstudiantes] = nuevoEstudiante;
                contadorEstudiantes++;

                Console.WriteLine("\n✓ Estudiante registrado exitosamente!");
            }
            catch (FormatException)
            {
                Console.WriteLine("\n✗ Error: El ID debe ser un número válido.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"\n✗ Error: {ex.Message}");
            }
        }

        // Método para mostrar todos los estudiantes registrados
        static void MostrarTodosEstudiantes()
        {
            Console.WriteLine("\n--- LISTA DE ESTUDIANTES REGISTRADOS ---");

            if (contadorEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            // Iterar a través del array de estudiantes
            for (int i = 0; i < contadorEstudiantes; i++)
            {
                Estudiante? estudiante = listaEstudiantes[i];
                if (estudiante != null)
                {
                    Console.WriteLine($"\nEstudiante #{i + 1}:");
                    estudiante.MostrarInformacion();
                }
            }

            Console.WriteLine($"\nTotal de estudiantes: {contadorEstudiantes}");
        }

        // Método para buscar estudiante por ID
        static void BuscarEstudiantePorId()
        {
            Console.WriteLine("\n--- BUSCAR ESTUDIANTE POR ID ---");

            if (contadorEstudiantes == 0)
            {
                Console.WriteLine("No hay estudiantes registrados.");
                return;
            }

            try
            {
                Console.Write("Ingrese el ID a buscar: ");
                string? idInput = Console.ReadLine();
                
                if (string.IsNullOrWhiteSpace(idInput))
                {
                    Console.WriteLine("\n✗ Error: El ID no puede estar vacío.");
                    return;
                }
                
                int idBuscar = int.Parse(idInput);
                bool encontrado = false;

                // Buscar en el array de estudiantes
                for (int i = 0; i < contadorEstudiantes; i++)
                {
                    Estudiante? estudiante = listaEstudiantes[i];
                    if (estudiante != null && estudiante.Id == idBuscar)
                    {
                        Console.WriteLine("\n✓ Estudiante encontrado:");
                        estudiante.MostrarInformacion();
                        encontrado = true;
                        break;
                    }
                }

                if (!encontrado)
                {
                    Console.WriteLine("\n✗ No se encontró ningún estudiante con ese ID.");
                }
            }
            catch (FormatException)
            {
                Console.WriteLine("\n✗ Error: Ingrese un ID válido (número entero).");
            }
        }
    }
}