using EDD_ListaEnlazada;

internal class Program
{
    private static void Main(string[] args)
    {
        // Operaciones básicas
        MiListaEnlazada lista = new MiListaEnlazada();

        lista.Agregar(10);
        lista.Agregar(20);
        lista.Agregar(30);
        Console.WriteLine("Después de agregar: " + lista);

        lista.Insertar(1, 15);
        Console.WriteLine("Insertar 15 en posición 1: " + lista);

        lista.Cambiar(0, 5);
        Console.WriteLine("Cambiar posición 0 por 5: " + lista);

        lista.EliminarPorValor(20);
        Console.WriteLine("Eliminar valor 20: " + lista);

        lista.EliminarPorPosicion(0);
        Console.WriteLine("Eliminar posición 0: " + lista);

        Console.WriteLine("Cantidad: " + lista.Cantidad);

        // Análisis numérico
        MiListaEnlazada numeros = new MiListaEnlazada();
        for (int i = 1; i <= 10; i++)
            numeros.Agregar(i);

        Console.WriteLine();
        Console.WriteLine("Lista de prueba: " + numeros);
        Console.WriteLine("Pares: " + numeros.ObtenerPares());
        Console.WriteLine("Primos: " + numeros.ObtenerPrimos());
        Console.WriteLine("¿7 es par? " + numeros.EsPar(7));
        Console.WriteLine("¿13 es primo? " + numeros.EsPrimo(13));
        Console.WriteLine("¿1 es primo? " + numeros.EsPrimo(1));

        // Búsquedas
        MiListaEnlazada busqueda = new MiListaEnlazada();
        busqueda.Agregar(10);
        busqueda.Agregar(20);
        busqueda.Agregar(10);
        busqueda.Agregar(30);
        busqueda.Agregar(10);

        Console.WriteLine();
        Console.WriteLine("Lista de búsqueda: " + busqueda);

        int posicion = busqueda.BusquedaSecuencial(30);
        if (posicion >= 0)
            Console.WriteLine("Búsqueda secuencial del 30: posición " + posicion);
        else
            Console.WriteLine("Búsqueda secuencial del 30: no encontrado");

        posicion = busqueda.BusquedaSecuencial(99);
        if (posicion >= 0)
            Console.WriteLine("Búsqueda secuencial del 99: posición " + posicion);
        else
            Console.WriteLine("Búsqueda secuencial del 99: no encontrado");

        posicion = busqueda.BusquedaSecuencialMejorada(30, out int comparaciones, out long tiempo);
        Console.WriteLine($"Búsqueda mejorada del 30: posición {posicion}, {comparaciones} comparaciones");
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempo));

        MiListaEnlazada posiciones = busqueda.BuscarTodos(10, out tiempo);
        Console.WriteLine("Posiciones del 10: " + posiciones.ToString(", "));
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempo));

        // Prueba con 500,000 registros
        Console.WriteLine();
        Console.WriteLine("--- Prueba con 500,000 registros ---");
        MiListaEnlazada grande = new MiListaEnlazada();
        grande.Llenar(500000);
        Console.WriteLine("Registros: " + grande.Cantidad);

        grande.BusquedaSecuencialMejorada(1001, out comparaciones, out tiempo);
        Console.WriteLine($"Búsqueda del 1001 (no existe): {comparaciones} comparaciones");
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempo));

        MiListaEnlazada todos = grande.BuscarTodos(500, out tiempo);
        Console.WriteLine("Apariciones del 500: " + todos.Cantidad);
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempo));
    }
}