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
    }
}