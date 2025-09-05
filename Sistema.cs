public class SistemaCadeteria
{
    public static void MostrarMenu()
    {
        Console.WriteLine("\n========  CADETERIA ========");
        Console.WriteLine("1. Dar de alta pedido");
        Console.WriteLine("2. Asignar pedido");
        Console.WriteLine("3. Cambiar de estado un pedido");
        Console.WriteLine("4. Reasignar pedido");
        Console.WriteLine("5. Mostrar datos cadeteria");
        Console.WriteLine("6. Mostrar pedidos");
        Console.WriteLine("7. Salir");
    }

    public static void MostrarCadeteria(Cadeteria cadeteria)
    {
        Console.WriteLine("\t---  Cadeteria ---");
        Console.WriteLine($"\tNombre: {cadeteria.Nombre}");
        Console.WriteLine($"\tTelefono: {cadeteria.Telefono}");
        MostrarCadetes(cadeteria.ListadoCadetes);
    }

    public static void MostrarCadetes(List<Cadete> cadetes)
    {
        Console.WriteLine("\tCadetes:");
        foreach (Cadete cadete in cadetes)
        {
            Console.WriteLine($"\t\t- Cadete {cadete.Id}");
            Console.WriteLine($"\t\t  Nombre: {cadete.Nombre}");
            Console.WriteLine($"\t\t  Direccion: {cadete.Direccion}");
            Console.WriteLine($"\t\t  Telefono: {cadete.Telefono}\n");
        }
    }

    public static void MostrarPedidos(Cadeteria cadeteria)
    {
        Console.WriteLine("\t---  Pedidos ---");
        if (!cadeteria.ListadoPedidos.Any())
        {
            Console.WriteLine("\tNo hay pedidos cargados.");
            return;
        }

        foreach (Pedido pedido in cadeteria.ListadoPedidos)
        {
            Console.WriteLine($"\t\t- Numero: {pedido.Nro}");
            Console.WriteLine($"\t\t  Observaciones: {pedido.Obs}");
            Console.WriteLine($"\t\t  Cliente: {pedido.Cliente.Nombre}");
            Console.WriteLine($"\t\t  Estado: {pedido.Estado}");
            Console.WriteLine($"\t\t  Cadete: {(pedido.CadeteAsignado != null ? pedido.CadeteAsignado.Nombre : "Sin asignar")}");
        }
    }

    public static Pedido AltaPedido(int nro)
    {
        string obs;
        string nombreCliente;
        string direccionCliente;
        long telefonoCliente;
        string datosReferenciaDireccionCliente;
        bool telefonoValido;

        Console.WriteLine("\t--- Alta pedido ---");
        Console.Write("\tIngrese las observaciones del pedido: ");
        obs = Console.ReadLine();

        Console.Write("\tIngrese el nombre del Cliente: ");
        nombreCliente = Console.ReadLine();

        Console.Write("\tIngrese la direccion del Cliente: ");
        direccionCliente = Console.ReadLine();

        Console.Write("\tIngrese los datos de referencia de la direccion: ");
        datosReferenciaDireccionCliente = Console.ReadLine();

        Console.Write("\tIngrese el telefono del Cliente: ");
        telefonoValido = long.TryParse(Console.ReadLine(), out telefonoCliente);

        while (!telefonoValido)
        {
            Console.Write("\tIngrese un telefono valido: ");
            telefonoValido = long.TryParse(Console.ReadLine(), out telefonoCliente);
        }
        Pedido pedido = new(nro, obs, "Pendiente", nombreCliente, direccionCliente, telefonoCliente, datosReferenciaDireccionCliente);

        return pedido;
    }

    public static bool CambiarEstadoPedido(Cadeteria cadeteria, int id)
    {
        var pedido = cadeteria.ListadoPedidos.Find(p => p.Nro == id);
        if (pedido != null)
        {
            if (pedido.Estado == "Pendiente")
            {
                pedido.Estado = "Completado";
            }
            else
            {
                Console.WriteLine("\tEste pedido ya fue entregado");
            }
            return true;
        }
        return false;
    }

    public static void AsignarPedido(Cadeteria cadeteria)
    {
        var sinAsignar = cadeteria.ListadoPedidos.Where(p => p.CadeteAsignado == null).ToList();
        if (!sinAsignar.Any())
        {
            Console.WriteLine("\tNo hay pedidos sin asignar.");
            return;
        }

        Console.WriteLine("\t--- Pedidos sin asignar ---");
        foreach (var p in sinAsignar)
        {
            Console.WriteLine($"\t{p.Nro} - {p.Obs} - Cliente: {p.Cliente.Nombre}");
        }

        int nroPedido;
        Console.Write("\tIngrese el número de pedido a asignar: ");
        while (!int.TryParse(Console.ReadLine(), out nroPedido) ||
               !sinAsignar.Any(p => p.Nro == nroPedido))
        {
            Console.Write("\tNúmero inválido. Reingrese: ");
        }

        MostrarMenuCadetes(cadeteria);
        int idCadete;
        Console.Write("\tIngrese el id del cadete: ");
        while (!int.TryParse(Console.ReadLine(), out idCadete) ||
               cadeteria.ListadoCadetes.All(c => c.Id != idCadete))
        {
            Console.Write("\tId inválido. Reingrese: ");
        }

        bool ok = cadeteria.AsignarCadeteAPedido(idCadete, nroPedido);
        Console.WriteLine(ok ? "\tPedido asignado." : "\tNo se pudo asignar el pedido.");
    }

    public static bool CambiarCadete(Cadeteria cadeteria, int idPedido)
    {
        var pedido = cadeteria.ListadoPedidos.Find(p => p.Nro == idPedido);
        if (pedido != null)
        {
            if (pedido.Estado != "Completado")
            {
                MostrarMenuCadetes(cadeteria);
                int idCadete;
                Console.Write("\tIngrese el id del nuevo cadete: ");
                while (!int.TryParse(Console.ReadLine(), out idCadete) ||
                       cadeteria.ListadoCadetes.All(c => c.Id != idCadete))
                {
                    Console.Write("\tId inválido. Reingrese: ");
                }

                bool ok = cadeteria.AsignarCadeteAPedido(idCadete, idPedido);
                if (ok) Console.WriteLine("\tPedido reasignado.");
                else Console.WriteLine("\tNo se pudo reasignar (pedido/estado inválido).");
                return true;
            }
            else
            {
                Console.WriteLine("\tEste pedido ya fue entregado");
                return true;
            }
        }
        return false;
    }

    public static void MostrarMenuCadetes(Cadeteria cadeteria)
    {
        foreach (Cadete cadete in cadeteria.ListadoCadetes)
        {
            Console.WriteLine($"\t{cadete.Id}. {cadete.Nombre}");
        }
    }

    public static void MostrarInforme(Cadeteria cadeteria)
    {
        int pedidosEntregadosTotales = cadeteria.ListadoPedidos.Count(p => p.Estado == "Completado");
        int pedidosPendientesTotales = cadeteria.ListadoPedidos.Count(p => p.Estado != "Completado");

        Console.WriteLine("\n--- Informe ---");
        foreach (Cadete cadete in cadeteria.ListadoCadetes)
        {
            int entregadosCadete = cadeteria.ListadoPedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == cadete.Id && p.Estado == "Completado");
            int pendientesCadete = cadeteria.ListadoPedidos.Count(p => p.CadeteAsignado != null && p.CadeteAsignado.Id == cadete.Id && p.Estado != "Completado");

            Console.WriteLine($"- Cadete {cadete.Nombre}");
            Console.WriteLine($"\tMonto ganado: ${cadeteria.JornalACobrar(cadete.Id)}");
            Console.WriteLine($"\tEnvios entregados: {entregadosCadete}");
            Console.WriteLine($"\tEnvios no entregados: {pendientesCadete}");
        }

        Console.WriteLine($"- Envios entregados totales: {pedidosEntregadosTotales}");
        Console.WriteLine($"- Envios pendientes totales: {pedidosPendientesTotales}");
        double promedio = cadeteria.ListadoCadetes.Count > 0 ? (double)(pedidosEntregadosTotales + pedidosPendientesTotales) / cadeteria.ListadoCadetes.Count : 0;
        Console.WriteLine($"- Promedio de envios por cadete: {promedio:F2}");
    }
}
