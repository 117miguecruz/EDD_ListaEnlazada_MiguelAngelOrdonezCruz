using EDD_ListaEnlazada;

internal class Program
{
    private static void Main(string[] args)
    {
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
    }
}