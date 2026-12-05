using System.Diagnostics;
using EDD_ListaEnlazada;

internal class Program
{
    // Lista con la que trabaja todo el menú
    private static MiListaEnlazada lista = new MiListaEnlazada();

    private static void Main()
    {
        int opcion;

        do
        {
            MostrarMenu();
            opcion = LeerEntero("Elige una opción: ");
            Console.WriteLine();

            switch (opcion)
            {
                case 1: OpcionAgregar(); break;
                case 2: OpcionInsertar(); break;
                case 3: OpcionEliminar(); break;
                case 4: OpcionCambiar(); break;
                case 5: OpcionMostrar(); break;
                case 6: OpcionLlenar(); break;
                case 7: OpcionObtenerPares(); break;
                case 8: OpcionObtenerPrimos(); break;
                case 9: OpcionBusquedaSecuencial(); break;
                case 10: OpcionBusquedaMejorada(); break;
                case 11: OpcionBuscarTodos(); break;
                case 12: OpcionBurbuja(); break;
                case 13: OpcionSeleccion(); break;
                case 14: OpcionInsercion(); break;
                case 15: Console.WriteLine("Programa terminado."); break;
                default: Console.WriteLine("Opción no válida. Elige un número del 1 al 15."); break;
            }

        } while (opcion != 15);
    }

    // Menú y entradas

    private static void MostrarMenu()
    {
        Console.WriteLine("--- LISTA ENLAZADA ---");
        Console.WriteLine($"Elementos en la lista: {lista.Cantidad:N0}");
        Console.WriteLine();
        Console.WriteLine(" 1. Agregar");
        Console.WriteLine(" 2. Insertar");
        Console.WriteLine(" 3. Eliminar");
        Console.WriteLine(" 4. Cambiar");
        Console.WriteLine(" 5. Mostrar Lista");
        Console.WriteLine(" 6. Llenar Aleatoriamente");
        Console.WriteLine(" 7. Obtener Pares");
        Console.WriteLine(" 8. Obtener Primos");
        Console.WriteLine(" 9. Búsqueda Secuencial");
        Console.WriteLine("10. Búsqueda Mejorada");
        Console.WriteLine("11. Buscar Todos");
        Console.WriteLine("12. Ordenamiento Burbuja");
        Console.WriteLine("13. Ordenamiento Selección");
        Console.WriteLine("14. Ordenamiento Inserción");
        Console.WriteLine("15. Salir");
        Console.WriteLine();
    }

    // Pide un entero y repite la pregunta hasta que la entrada sea válida
    private static int LeerEntero(string mensaje)
    {
        while (true)
        {
            Console.Write(mensaje);
            string? texto = Console.ReadLine();

            if (int.TryParse(texto, out int numero))
                return numero;

            Console.WriteLine("Entrada no válida. Escribe un número entero.");
        }
    }

    // Muestra el tiempo de un cronómetro en las cuatro unidades
    private static void MostrarTiempo(Stopwatch cronometro)
    {
        long nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
    }

    private static bool ValidarListaNoVacia()
    {
        if (lista.EstaVacia)
        {
            Console.WriteLine("La lista está vacía. Agrega o genera datos primero.");
            return false;
        }
        return true;
    }

    // Gestión de datos

    private static void OpcionAgregar()
    {
        int valor = LeerEntero("Valor a agregar: ");

        Stopwatch cronometro = Stopwatch.StartNew();
        lista.Agregar(valor);
        cronometro.Stop();

        Console.WriteLine($"Se agregó {valor} al final de la lista.");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionInsertar()
    {
        int posicion = LeerEntero($"Posición (0 a {lista.Cantidad}): ");
        int valor = LeerEntero("Valor a insertar: ");

        Stopwatch cronometro = Stopwatch.StartNew();
        bool insertado = lista.Insertar(posicion, valor);
        cronometro.Stop();

        if (insertado)
            Console.WriteLine($"Se insertó {valor} en la posición {posicion}.");
        else
            Console.WriteLine("Posición inválida: no se insertó nada.");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionEliminar()
    {
        Console.WriteLine("1. Eliminar por posición");
        Console.WriteLine("2. Eliminar por valor");
        int modo = LeerEntero("Elige: ");

        if (modo != 1 && modo != 2)
        {
            Console.WriteLine("Opción no válida.");
            return;
        }

        bool eliminado;
        Stopwatch cronometro;

        if (modo == 1)
        {
            int posicion = LeerEntero("Posición a eliminar: ");
            cronometro = Stopwatch.StartNew();
            eliminado = lista.EliminarPorPosicion(posicion);
            cronometro.Stop();
        }
        else
        {
            int valor = LeerEntero("Valor a eliminar (primera aparición): ");
            cronometro = Stopwatch.StartNew();
            eliminado = lista.EliminarPorValor(valor);
            cronometro.Stop();
        }

        if (eliminado)
            Console.WriteLine("Elemento eliminado.");
        else
            Console.WriteLine("No se eliminó nada: la posición es inválida o el valor no existe.");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionCambiar()
    {
        int posicion = LeerEntero("Posición a modificar: ");
        int valor = LeerEntero("Nuevo valor: ");

        Stopwatch cronometro = Stopwatch.StartNew();
        bool cambiado = lista.Cambiar(posicion, valor);
        cronometro.Stop();

        if (cambiado)
            Console.WriteLine($"La posición {posicion} ahora vale {valor}.");
        else
            Console.WriteLine("Posición inválida: no se cambió nada.");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionMostrar()
    {
        if (lista.EstaVacia)
        {
            Console.WriteLine("La lista está vacía.");
            return;
        }

        if (lista.Cantidad <= 100)
        {
            lista.Mostrar();
            return;
        }

        Console.WriteLine($"La lista tiene {lista.Cantidad:N0} elementos.");
        Console.Write("¿Mostrar todos? (s/n, con 'n' se muestran los primeros 100): ");
        string? respuesta = Console.ReadLine();

        if (respuesta != null && respuesta.Trim().ToLower() == "s")
            lista.Mostrar(lista.Cantidad);
        else
            lista.Mostrar();
        Console.WriteLine();
    }

    private static void OpcionLlenar()
    {
        int cantidad = LeerEntero("¿Cuántos valores aleatorios (1 a 1000) quieres generar? ");

        if (cantidad <= 0)
        {
            Console.WriteLine("La cantidad debe ser mayor que 0.");
            return;
        }

        if (!lista.EstaVacia)
        {
            Console.Write("La lista ya tiene datos. ¿Vaciarla antes de llenar? (s/n): ");
            string? respuesta = Console.ReadLine();

            if (respuesta != null && respuesta.Trim().ToLower() == "s")
                lista.Vaciar();
        }

        Stopwatch cronometro = Stopwatch.StartNew();
        lista.Llenar(cantidad);
        cronometro.Stop();

        Console.WriteLine($"Se agregaron {cantidad:N0} valores. Total en la lista: {lista.Cantidad:N0}");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    // Análisis numérico

    private static void OpcionObtenerPares()
    {
        Stopwatch cronometro = Stopwatch.StartNew();
        MiListaEnlazada pares = lista.ObtenerPares();
        cronometro.Stop();

        Console.WriteLine($"Cantidad de pares: {pares.Cantidad:N0}");
        pares.Mostrar();
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionObtenerPrimos()
    {
        Stopwatch cronometro = Stopwatch.StartNew();
        MiListaEnlazada primos = lista.ObtenerPrimos();
        cronometro.Stop();

        Console.WriteLine($"Cantidad de primos: {primos.Cantidad:N0}");
        primos.Mostrar();
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    // Búsquedas

    private static void OpcionBusquedaSecuencial()
    {
        int valor = LeerEntero("Valor a buscar: ");

        Stopwatch cronometro = Stopwatch.StartNew();
        int posicion = lista.BusquedaSecuencial(valor);
        cronometro.Stop();

        if (posicion >= 0)
            Console.WriteLine($"El valor {valor} se encontró en la posición {posicion}.");
        else
            Console.WriteLine($"El valor {valor} no se encontró en la lista.");
        MostrarTiempo(cronometro);
        Console.WriteLine();
    }

    private static void OpcionBusquedaMejorada()
    {
        int valor = LeerEntero("Valor a buscar: ");

        int posicion = lista.BusquedaSecuencialMejorada(valor, out int comparaciones, out long nanosegundos);

        if (posicion >= 0)
            Console.WriteLine($"El valor {valor} se encontró en la posición {posicion}.");
        else
            Console.WriteLine($"El valor {valor} no se encontró en la lista.");

        Console.WriteLine($"Comparaciones realizadas: {comparaciones:N0}");
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
        Console.WriteLine();
    }

    private static void OpcionBuscarTodos()
    {
        int valor = LeerEntero("Valor a buscar: ");

        MiListaEnlazada posiciones = lista.BuscarTodos(valor, out long nanosegundos);

        if (posiciones.EstaVacia)
        {
            Console.WriteLine($"El valor {valor} no se encontró en la lista.");
        }
        else
        {
            Console.WriteLine($"Apariciones del {valor}: {posiciones.Cantidad:N0}");
            Console.Write("Posiciones: ");
            posiciones.Mostrar(100, ", ");
        }
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
        Console.WriteLine();
    }

    // Ordenamientos

    private static void OpcionBurbuja()
    {
        if (!ValidarListaNoVacia())
            return;

        Console.WriteLine("Antes:");
        lista.Mostrar();

        Console.WriteLine("Ordenando...");
        lista.OrdenamientoBurbuja(out long nanosegundos);

        Console.WriteLine("Después:");
        lista.Mostrar();
        Console.WriteLine("¿Quedó ordenada? " + lista.EstaOrdenada());
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
        Console.WriteLine();
    }

    private static void OpcionSeleccion()
    {
        if (!ValidarListaNoVacia())
            return;

        Console.WriteLine("Antes:");
        lista.Mostrar();

        Console.WriteLine("Ordenando...");
        lista.OrdenamientoSeleccion(out long nanosegundos);

        Console.WriteLine("Después:");
        lista.Mostrar();
        Console.WriteLine("¿Quedó ordenada? " + lista.EstaOrdenada());
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
        Console.WriteLine();
    }

    private static void OpcionInsercion()
    {
        if (!ValidarListaNoVacia())
            return;

        Console.WriteLine("Antes:");
        lista.Mostrar();

        Console.WriteLine("Ordenando...");
        lista.OrdenamientoInsercion(out long nanosegundos);

        Console.WriteLine("Después:");
        lista.Mostrar();
        Console.WriteLine("¿Quedó ordenada? " + lista.EstaOrdenada());
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(nanosegundos));
        Console.WriteLine();
    }
}