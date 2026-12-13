List<Tarea> tareas = new();
bool salir = false;

while (!salir)
{
    Console.WriteLine("\n=== GESTOR DE TAREAS ===");
    Console.WriteLine("1. Agregar tarea");
    Console.WriteLine("2. Listar tareas");
    Console.WriteLine("3. Marcar como hecha");
    Console.WriteLine("4. Eliminar tarea");
    Console.WriteLine("5. Salir");
    Console.Write("Seleccione una opción: ");

    string? opcion = Console.ReadLine();

    switch (opcion)
    {
        case "1":
            Console.Write("Nombre de la tarea: ");
            string nombre = (Console.ReadLine() ?? "").Trim();
            if (string.IsNullOrEmpty(nombre))
            {
                Console.WriteLine("El nombre no puede estar vacío.");
                break;
            }
            Console.Write("Prioridad (1=Alta, 2=Media, 3=Baja): ");
            if (!int.TryParse(Console.ReadLine(), out int prioridad) || prioridad < 1 || prioridad > 3)
            {
                Console.WriteLine("Prioridad inválida. Debe ser 1, 2 o 3.");
                break;
            }
            tareas.Add(new Tarea { Nombre = nombre, Prioridad = prioridad, Completada = false });
            Console.WriteLine("Tarea agregada correctamente.");
            break;
        case "2":
            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas registradas.");
                break;
            }
            var ordenadas = tareas.OrderBy(t => t.Prioridad).ToList();
            for (int i = 0; i < ordenadas.Count; i++)
            {
                string estado = ordenadas[i].Completada ? "X" : " ";
                Console.WriteLine($"{i + 1}. [{estado}] {ordenadas[i].Nombre} (Prioridad: {ordenadas[i].Prioridad})");
            }
            break;
        case "3":
            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas para marcar.");
                break;
            }
            var listaMarcar = tareas.OrderBy(t => t.Prioridad).ToList();
            Console.Write("Número de tarea a marcar como hecha: ");
            if (int.TryParse(Console.ReadLine(), out int numMarcar) && numMarcar >= 1 && numMarcar <= listaMarcar.Count)
            {
                listaMarcar[numMarcar - 1].Completada = true;
                Console.WriteLine("Tarea marcada como completada.");
            }
            else
            {
                Console.WriteLine("Número de tarea inválido.");
            }
            break;
        case "4":
            if (tareas.Count == 0)
            {
                Console.WriteLine("No hay tareas para eliminar.");
                break;
            }
            var listaEliminar = tareas.OrderBy(t => t.Prioridad).ToList();
            Console.Write("Número de tarea a eliminar: ");
            if (int.TryParse(Console.ReadLine(), out int numEliminar) && numEliminar >= 1 && numEliminar <= listaEliminar.Count)
            {
                tareas.Remove(listaEliminar[numEliminar - 1]);
                Console.WriteLine("Tarea eliminada correctamente.");
            }
            else
            {
                Console.WriteLine("Número de tarea inválido.");
            }
            break;
        case "5":
            salir = true;
            Console.WriteLine("Saliendo del programa...");
            break;
        default:
            Console.WriteLine("Opción no válida.");
            break;
    }
}