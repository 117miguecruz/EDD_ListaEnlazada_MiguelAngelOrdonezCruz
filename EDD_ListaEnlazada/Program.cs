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

        // Ordenamientos
        Console.WriteLine();
        Console.WriteLine("--- Ordenamientos ---");

        MiListaEnlazada burbuja = new MiListaEnlazada();
        burbuja.Agregar(8);
        burbuja.Agregar(5);
        burbuja.Agregar(1);
        burbuja.Agregar(9);
        Console.WriteLine("Burbuja, antes:   " + burbuja);
        burbuja.OrdenamientoBurbuja(out long tiempoBurbuja);
        Console.WriteLine("Burbuja, después: " + burbuja);
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempoBurbuja));

        MiListaEnlazada seleccion = new MiListaEnlazada();
        seleccion.Agregar(15);
        seleccion.Agregar(8);
        seleccion.Agregar(20);
        seleccion.Agregar(2);
        Console.WriteLine("Selección, antes:   " + seleccion);
        seleccion.OrdenamientoSeleccion(out long tiempoSeleccion);
        Console.WriteLine("Selección, después: " + seleccion);
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempoSeleccion));

        MiListaEnlazada insercion = new MiListaEnlazada();
        insercion.Agregar(9);
        insercion.Agregar(4);
        insercion.Agregar(7);
        insercion.Agregar(3);
        Console.WriteLine("Inserción, antes:   " + insercion);
        insercion.OrdenamientoInsercion(out long tiempoInsercion);
        Console.WriteLine("Inserción, después: " + insercion);
        Console.WriteLine("Tiempo: " + MedidorTiempo.Formatear(tiempoInsercion));

        // Comparación de rendimiento: cada vez se duplica la cantidad
        Console.WriteLine();
        Console.WriteLine("--- Comparación de rendimiento ---");
        CompararOrdenamientos(5000);
        CompararOrdenamientos(10000);
        CompararOrdenamientos(20000);
    }

    // Ordena los mismos datos aleatorios con los tres algoritmos
    private static void CompararOrdenamientos(int cantidad)
    {
        MiListaEnlazada original = new MiListaEnlazada();
        original.Llenar(cantidad);

        MiListaEnlazada copiaBurbuja = original.Copiar();
        MiListaEnlazada copiaSeleccion = original.Copiar();
        MiListaEnlazada copiaInsercion = original.Copiar();

        copiaBurbuja.OrdenamientoBurbuja(out long tiempoBurbuja);
        copiaSeleccion.OrdenamientoSeleccion(out long tiempoSeleccion);
        copiaInsercion.OrdenamientoInsercion(out long tiempoInsercion);

        Console.WriteLine($"{cantidad} registros:");
        Console.WriteLine($"  Burbuja   (ordenada: {copiaBurbuja.EstaOrdenada()}): " + MedidorTiempo.Formatear(tiempoBurbuja));
        Console.WriteLine($"  Selección (ordenada: {copiaSeleccion.EstaOrdenada()}): " + MedidorTiempo.Formatear(tiempoSeleccion));
        Console.WriteLine($"  Inserción (ordenada: {copiaInsercion.EstaOrdenada()}): " + MedidorTiempo.Formatear(tiempoInsercion));
    }
}