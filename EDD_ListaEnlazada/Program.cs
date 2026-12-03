using EDD_ListaEnlazada;

internal class Program
{
    private static void Main(string[] args)
    {
        Nodo primero = new Nodo(10);
        primero.Siguiente = new Nodo(20);

        Console.WriteLine($"{primero.Dato} -> {primero.Siguiente.Dato}");
    }
}