using Academia.Persona;
using Academia.Usuario;
using static System.Runtime.InteropServices.JavaScript.JSType;

// Asegúrate de que existe una clase llamada Usuario en el espacio de nombres Usuario.
// Si no existe, debes crearla en el archivo correspondiente.

class Program {
    static List<Usuario> usuarios = new List<Usuario>();
    static List<Persona> personas = new List<Persona>();
    static int idActual = 1;
    static bool b = false;
    static void Main()
    {
        var prueba1 = new Usuario("Pilar", "Zabalatra", 34123, "Brownie123");
        var prueba2 = new Usuario("Juan", "Perez", 12345, "Password123");
        usuarios.Add(prueba1);
        usuarios.Add(prueba2);
        var prueba3 = new Persona("Pilar", "Zabalatra", "Calle Falsa 123", 34123, "Brownie123", "01/01/2000", 123456789, "piluwu@gmail.com");
        var prueba4 = new Persona("Juan", "Perez", "Calle Verdadera 456", 12345, "Password123", "02/02/1990", 987654321, "perezJuan@gmail.com");
        personas.Add(prueba3);
        personas.Add(prueba4);

        while (!b) { 
            Console.WriteLine("=== Bienvenido al sistema de gestión de usuarios ===");  
            Console.WriteLine("1. ABM Usuario");
            Console.WriteLine("2. ABM Persona"); 
            int op = inputInt();
            bool salir = false;
            if (op == 1) 
            { 
                while (!salir)
                    {
                        Console.WriteLine("\n === ABM de Usuario ===");
                        Console.WriteLine("1. Alta");
                        Console.WriteLine("2. Baja");
                        Console.WriteLine("3. Modificación");
                        Console.WriteLine("4. Listado");
                        Console.WriteLine("0. Salir");
                        Console.Write("Opción: ");

                        string opcion = inputString();

                        switch (opcion)
                        {
                
                            case "1":
                                var usuario = AltaUsuario();
                                usuarios.Add(usuario);
                            break;
                            case "2":
                                BajaUsuario(usuarios);
                                // Arreglar el tema de los nulos para los readLine
                                break;
                            case "3":
                                ModificarUsuario(usuarios);
                                break;
                            case "4":
                                ListarUsuarios(usuarios);
                                break;
                            case "0":
                                salir = true;
                                break;
                            default:
                                Console.WriteLine("Opción inválida.");
                                break;
                
                        }

                        

                }
            }
            else if (op == 2)
            {
                while (!salir)
                {
                    Console.WriteLine("\n === ABM de Persona===");
                    Console.WriteLine("1. Alta");
                    Console.WriteLine("2. Baja");
                    Console.WriteLine("3. Modificación");
                    Console.WriteLine("4. Listado");
                    Console.WriteLine("0. Salir");
                    Console.Write("Opción: ");
                    int opciones = inputInt();   
                    switch (opciones)
                    {
                        case 1:
                            
                            var persona = AltaPersona();
                            personas.Add(persona);
                            break;
                        case 2:    
                            BajaPersona(personas);
                            break;
                        case 3:
                            ModificarPersona(personas);
                            break;
                        case 4:
                            ListarPersonas(personas);
                            break;
                        case 0:
                            salir = true;
                            break;  

                    }
                }
            }
            else
            {
                Console.WriteLine("Opción inválida. Por favor, intente nuevamente.");
            }
        }
    }

    static Usuario AltaUsuario()
    {
        Console.WriteLine("\n== Alta de Usuario ==");

        Console.Write("Nombre: ");
        string nombre = inputString();

        Console.Write("Apellido: ");
        string apellido = inputString();

        Console.Write("Legajo: ");
        int legajo = int.Parse(inputString());

        Console.Write("Password: ");
        string password = inputString();

        // Crear usuario usando el constructor correcto
        var usuario = new Usuario(nombre, apellido, legajo, password);

        return usuario;
    }
    static void BajaUsuario(List<Usuario> usuarios)
    {
        Console.WriteLine(" \n Indique el id de la persona a eliminar: ");
        int idUsuario = inputInt();
        var usu = usuarios.FirstOrDefault(u => u.DevolverId() == idUsuario);
        if (usu == null)
        {
            Console.WriteLine("Persona no encontrada. \n ");
            return;
        }
        else
        {
            Console.WriteLine("Persona encontrada: " + usu.Nombre + " " + usu.Apellido);
            Console.WriteLine("Desea borrar la persona? (S/N)");
            string op = inputString();
            if (op?.ToUpper() == "S")
            {
                Console.WriteLine("Persona borrada. \n");
                int indice = usuarios.FindIndex(u => u.DevolverId() == idUsuario);
                usuarios.RemoveAt(indice);
                return;
            }

        }
    }

    static void BajaPersona(List<Persona> personas)
    {
        Console.WriteLine("\n Indique el id de la persona a eliminar: ");
        int idBorrarPersona = inputInt();
        var per = personas.FirstOrDefault(p => p.DevolverIdPersona() == idBorrarPersona);
        if (per == null)
        {
            Console.WriteLine("Persona no encontrada.");
            return;
        }
        else
        {
            Console.WriteLine("Persona encontrada: " + per.Nombre + " " + per.Apellido);
            Console.WriteLine("Desea borrar la persona? (S/N)");
            string op = inputString();
            if (op?.ToUpper() == "S")
            {
                Console.WriteLine("Persona borrada. \n");
                int indice = personas.FindIndex(p => p.DevolverIdPersona() == idBorrarPersona);
                personas.RemoveAt(indice);
                return;
            }

        }
    }

    static void ModificarUsuario(List<Usuario> usuarios)
    {

        Console.WriteLine("\n== Modificación de Usuario ==");
        Console.WriteLine("Ingrese el ID del usuario a modificar: ");
        bool b = false;
        while (b == false) { 
            int idUsuario = inputInt();
            var usu = usuarios.FirstOrDefault(u => u.DevolverId() == idUsuario);
            if (usu != null)
            {
                int op = 0;
                while (op == 0)
                {
                    Console.WriteLine("Que desea modificar?");
                    Console.WriteLine("1. Nombre");
                    Console.WriteLine("2. Apellido");
                    Console.WriteLine("0. Salir \n");
                    switch(inputInt())
                    {
                        case 1:
                            Console.Write("Nuevo Nombre: ");
                            string nuevoNombre = inputString();
                            usu.Nombre = nuevoNombre;
                            Console.WriteLine("Nombre modificado.");
                            break;
                        case 2:
                            Console.Write("Nuevo Apellido: ");
                            string nuevoApellido = inputString();
                            usu.Apellido = nuevoApellido;
                            Console.WriteLine("Apellido modificado.");
                            break;
                        case 0:
                            op = 1; // Salir del bucle
                            break;
                        default:
                            Console.WriteLine("Opción inválida.");
                            break;
                    }
                }
               

            }
            else
            {
                Console.WriteLine("Usuario no encontrado.");
            }
        }
        
    }


    static void ModificarPersona(List<Persona> personas)
    {
        Console.WriteLine("Indique el id de la persona a modificar: ");
        int idPersona = inputInt();
        var per = personas.FirstOrDefault(p => p.DevolverIdPersona() == idPersona);
        int op = 0;
        if (per != null)
        {
            int indice = personas.FindIndex(p => p.DevolverIdPersona() == idPersona);
            while (op == 0)
            {
                Console.WriteLine("Que desea modificar?");
                Console.WriteLine("1. Nombre");
                Console.WriteLine("2. Apellido");
                Console.WriteLine("3. Direccion");
                Console.WriteLine("4. Telefono");
                Console.WriteLine("5. Email");
                Console.WriteLine("0. Salir \n");
                switch (inputInt())
                {
                    case 1:
                        Console.Write("Nuevo Nombre: ");
                        string nuevoNombre = inputString();
                        per.Nombre = nuevoNombre;
                        Console.WriteLine("Nombre modificado.");
                        break;
                    case 2:
                        Console.Write("Nuevo Apellido: ");
                        string nuevoApellido = inputString();
                        per.Apellido = nuevoApellido;
                        Console.WriteLine("Apellido modificado.");
                        break;
                    case 3:
                        Console.Write("Nueva Direccion: ");
                        string nuevaDireccion = inputString();
                        per.Direccion = nuevaDireccion;
                        Console.WriteLine("Direccion modificado.");
                        break;
                    case 4:
                        Console.Write("Nuevo Telefono: ");
                        int nuevoTelefono = inputInt();
                        per.Telefono = nuevoTelefono;
                        Console.WriteLine("Telefono modificado.");
                        break;
                    case 5:
                        Console.Write("Nuevo Email: ");
                        string nuevoEmail = inputString();
                        per.Email = nuevoEmail;
                        Console.WriteLine("Email modificado.");
                        break;
                    case 0:
                        op = 1; // Salir del bucle
                        break;
                    default:
                        Console.WriteLine("Opción inválida.");
                        break;
                }
            }
            personas[indice] = per; // Actualizar la lista con los cambios
        }
        else
        {
            Console.WriteLine("Persona no encontrada.");
        }

    }

    static void ListarPersonas(List<Persona> personas)
    {
        Console.WriteLine("\n== Listado de Usuarios ==");

        if (personas.Count == 0)
        {
            Console.WriteLine("No hay usuarios cargados.");
        }
        else
        {

            foreach (var per in personas)
            {
                Console.WriteLine("ID: {0} \n Nombre: {1}  \n Apellido: {2}  \n Direccion: {3} \n Legajo de la Persona: {4} \n Fecha Nacimiento: {5} \n Telefono: {6} \n Email: {7}", per.DevolverIdPersona(), per.Nombre, per.Apellido, per.Direccion, per.LegajoPersona, per.FechaNacimiento, per.Telefono, per.Email);

            }
        }
    }

    static void ListarUsuarios(List<Usuario> usuarios)
    {
        Console.WriteLine("\n== Listado de Usuarios ==");

        if (usuarios.Count == 0)
        {
            Console.WriteLine("No hay usuarios cargados.");
        }
        else
        {
            
            foreach (var usuario in usuarios)
            { 
                Console.WriteLine("ID: {3} Nombre: {0} {1}, Legajo: {2}", usuario.Nombre, usuario.Apellido, usuario.Legajo, usuario.DevolverId());

            }
        }
    }

    static Persona AltaPersona()
    {
        Console.WriteLine("\n== Alta de Persona ==");

        Console.Write("Nombre: ");
        string nombre = inputString();

        Console.Write("Apellido: ");
        string apellido = inputString();

        Console.Write("Direccion: ");
        string direccion = inputString();

        Console.Write("Legajo: ");
        int legajoPersona = inputInt();

        Console.Write("Password: ");
        string password = inputString();

        Console.Write("Fecha de Nacimiento: ");
        string fechaNacimiento = inputString();

        Console.Write("Telefono: ");
        int telefono = inputInt();

        Console.Write("Email: ");
        string email = inputString();

        var persona = new Persona(nombre, apellido, direccion, legajoPersona, password, fechaNacimiento, telefono, email );

        return persona;
    }
    static int inputInt()
    {
        while (true)
        {
            string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input) || !int.TryParse(input, out int result))
            {
                Console.WriteLine("El campo debe ser un número válido. Por favor, ingrese un valor.");
            }
            else
            {
                return result;
            }
        }
    }
    static string inputString()
    {
        while (true)
        {

          string? input = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(input))
            {
                Console.WriteLine("El campo no puede estar vacío. Por favor, ingrese un valor.");
            }
            else
            {
                return input;
            }
        }
    }

}


