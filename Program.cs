using System;
using System.Collections.Generic;

Console.WriteLine("Bienvenido a mi lista de Contactes");

bool running = true;
Agenda agenda = new Agenda();

while (running)
{
    try
    {
        Console.WriteLine("\n--- MENÚ ---");
        Console.WriteLine("1. Agregar contacto");
        Console.WriteLine("2. Mostrar contactos");
        Console.WriteLine("3. Eliminar contacto");
        Console.WriteLine("4. Salir");
        Console.Write("Seleccione una opción: ");

        int opcion = int.Parse(Console.ReadLine());

        switch (opcion)
        {
            case 1:
                agenda.Agregar();
                break;

            case 2:
                agenda.Mostrar();
                break;

            case 3:
                agenda.Eliminar();
                break;

            case 4:
                running = false;
                break;

            default:
                Console.WriteLine("Opción no válida.");
                break;
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Error: {ex.Message}");
    }
}

Console.WriteLine("Programa finalizado.");
 
//     conct

public class Agenda
{
    private List<int> ids = new List<int>();
    private Dictionary<int, string> names = new Dictionary<int, string>();
    private Dictionary<int, string> lastnames = new Dictionary<int, string>();
    private Dictionary<int, string> addresses = new Dictionary<int, string>();
    private Dictionary<int, string> telephones = new Dictionary<int, string>();
    private Dictionary<int, string> emails = new Dictionary<int, string>();

    private int nextId = 1;

    // añadir contac
    public void Agregar()
    {
        try
        {
            Console.Write("Nombre: ");
            string name = Console.ReadLine();

            Console.Write("Apellido: ");
            string lastname = Console.ReadLine();

            Console.Write("Dirección: ");
            string address = Console.ReadLine();

            Console.Write("Teléfono: ");
            string phone = Console.ReadLine();

            Console.Write("Email: ");
            string email = Console.ReadLine();

            int id = nextId++;

            ids.Add(id);
            names[id] = name;
            lastnames[id] = lastname;
            addresses[id] = address;
            telephones[id] = phone;
            emails[id] = email;

            Console.WriteLine("Contacto agregado correctamente.");
        }
        catch
        {
            Console.WriteLine("Error al agregar contacto.");
        }
    }

    // ver contac
    public void Mostrar()
    {
        if (ids.Count == 0)
        {
            Console.WriteLine("No hay contactos guardados.");
            return;
        }

        Console.WriteLine("\n--- LISTA DE CONTACTOS ---");

        foreach (int id in ids)
        {
            Console.WriteLine($"ID: {id}");
            Console.WriteLine($"Nombre: {names[id]}");
            Console.WriteLine($"Apellido: {lastnames[id]}");
            Console.WriteLine($"Dirección: {addresses[id]}");
            Console.WriteLine($"Teléfono: {telephones[id]}");
            Console.WriteLine($"Email: {emails[id]}");
            Console.WriteLine("--------------------------------------");
        }
    }

    // ------------------ ELIMINAR CONTACTO ------------------
    public void Eliminar()
    {
        try
        {
            Console.Write("Ingrese el ID del contacto a eliminar: ");
            int id = int.Parse(Console.ReadLine());

            if (!ids.Contains(id))
            {
                Console.WriteLine("El contacto no existe.");
                return;
            }

            ids.Remove(id);
            names.Remove(id);
            lastnames.Remove(id);
            addresses.Remove(id);
            telephones.Remove(id);
            emails.Remove(id);

            Console.WriteLine("Contacto eliminado correctamente.");
        }
        catch
        {
            Console.WriteLine("Error al intentar eliminar el contacto.");
        }
    }
}
