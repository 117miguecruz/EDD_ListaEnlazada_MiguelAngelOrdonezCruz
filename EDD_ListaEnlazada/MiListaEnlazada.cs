using System.Diagnostics;
using System.Text;

namespace EDD_ListaEnlazada
{
    public class MiListaEnlazada
    {
        private Nodo? _inicio;
        private Nodo? _fin;
        private int _cantidad;

        public bool EstaVacia => _cantidad == 0;
        public int Cantidad => _cantidad;

        // Inserta al final
        public void Agregar(int dato)
        {
            Nodo nuevo = new Nodo(dato);

            if (_inicio == null)
            {
                _inicio = nuevo;
                _fin = nuevo;
            }
            else
            {
                _fin!.Siguiente = nuevo;
                _fin = nuevo;
            }
            _cantidad++;
        }

        // Inserta en una posición
        public bool Insertar(int posicion, int dato)
        {
            if (posicion < 0 || posicion > _cantidad)
                return false;

            if (posicion == _cantidad)
            {
                Agregar(dato);
                return true;
            }

            Nodo nuevo = new Nodo(dato);

            if (posicion == 0)
            {
                nuevo.Siguiente = _inicio;
                _inicio = nuevo;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1)!;
                nuevo.Siguiente = anterior.Siguiente;
                anterior.Siguiente = nuevo;
            }
            _cantidad++;
            return true;
        }

        // Elimina el nodo de una posición
        public bool EliminarPorPosicion(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return false;

            if (posicion == 0)
            {
                _inicio = _inicio!.Siguiente;
                if (_inicio == null)
                    _fin = null;
            }
            else
            {
                Nodo anterior = ObtenerNodo(posicion - 1)!;
                Nodo eliminado = anterior.Siguiente!;
                anterior.Siguiente = eliminado.Siguiente;
                if (eliminado == _fin)
                    _fin = anterior;
            }
            _cantidad--;
            return true;
        }

        // Elimina la primera aparición de un valor
        public bool EliminarPorValor(int valor)
        {
            Nodo? anterior = null;
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (actual.Dato == valor)
                {
                    if (anterior == null)
                        _inicio = actual.Siguiente;
                    else
                        anterior.Siguiente = actual.Siguiente;

                    if (actual == _fin)
                        _fin = anterior;

                    _cantidad--;
                    return true;
                }
                anterior = actual;
                actual = actual.Siguiente;
            }
            return false;
        }

        // Cambia el valor de una posición
        public bool Cambiar(int posicion, int nuevoValor)
        {
            Nodo? nodo = ObtenerNodo(posicion);
            if (nodo == null)
                return false;

            nodo.Dato = nuevoValor;
            return true;
        }

        // Agrega valores aleatorios al final de la lista
        public void Llenar(int cantidad, int minimo = 1, int maximo = 1000)
        {
            Random aleatorio = new Random();
            for (int i = 0; i < cantidad; i++)
                Agregar(aleatorio.Next(minimo, maximo + 1));
        }

        // ToString
        public override string ToString()
        {
            return ToString(" -> ");
        }

        public string ToString(string separador)
        {
            if (_inicio == null)
                return "La lista está vacía.";

            StringBuilder sb = new StringBuilder();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                sb.Append(actual.Dato);
                if (actual.Siguiente != null)
                    sb.Append(separador);
                actual = actual.Siguiente;
            }
            return sb.ToString();
        }

        // Imprime la lista en consola.
        public void Mostrar(int limite = 100, string separador = " -> ")
        {
            if (_inicio == null)
            {
                Console.WriteLine("La lista está vacía.");
                return;
            }

            Nodo? actual = _inicio;
            int mostrados = 0;

            while (actual != null && mostrados < limite)
            {
                Console.Write(actual.Dato);
                if (actual.Siguiente != null && mostrados < limite - 1)
                    Console.Write(separador);
                actual = actual.Siguiente;
                mostrados++;
            }
            Console.WriteLine();

            if (actual != null)
                Console.WriteLine($"... (se muestran los primeros {limite} de {_cantidad:N0} elementos)");
        }

        // Elimina todos los nodos de la lista
        public void Vaciar()
        {
            _inicio = null;
            _fin = null;
            _cantidad = 0;
        }

        // Recorre hasta una posición
        private Nodo? ObtenerNodo(int posicion)
        {
            if (posicion < 0 || posicion >= _cantidad)
                return null;

            Nodo? actual = _inicio;
            for (int i = 0; i < posicion; i++)
                actual = actual!.Siguiente;

            return actual;
        }

        // Método EsPar
        public bool EsPar(int numero)
        {
            return numero % 2 == 0;
        }

        // Método EsPrimo
        public bool EsPrimo(int numero)
        {
            if (numero < 2)
                return false;

            if (numero == 2)
                return true;

            if (numero % 2 == 0)
                return false;

            for (long i = 3; i * i <= numero; i += 2)
            {
                if (numero % i == 0)
                    return false;
            }
            return true;
        }

        // Devuelve una lista nueva solo con los números pares
        public MiListaEnlazada ObtenerPares()
        {
            MiListaEnlazada pares = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPar(actual.Dato))
                    pares.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return pares;
        }

        // Devuelve una lista nueva solo con los números primos
        public MiListaEnlazada ObtenerPrimos()
        {
            MiListaEnlazada primos = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                if (EsPrimo(actual.Dato))
                    primos.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            
            return primos;
        }

        // Métodos de búsqueda

        // Recorre la lista nodo por nodo.
        public int BusquedaSecuencial(int valor)
        {
            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    return posicion;

                actual = actual.Siguiente;
                posicion++;
            }
            return -1;
        }

        // Recorre la lista nodo por nodo ,contando las comparaciones
        public int BusquedaSecuencialMejorada(int valor, out int comparaciones, out long nanosegundos)
        {
            Stopwatch cronometro = Stopwatch.StartNew();
            comparaciones = 0;
            int resultado = -1;

            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                comparaciones++;

                if (actual.Dato == valor)
                {
                    resultado = posicion;
                    break;
                }

                actual = actual.Siguiente;
                posicion++;
            }

            cronometro.Stop();
            nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
            return resultado;
        }

        // Recorre toda la lista y devuelve las posiciones donde aparece el valor en una lista nueva.
        public MiListaEnlazada BuscarTodos(int valor, out long nanosegundos)
        {
            Stopwatch cronometro = Stopwatch.StartNew();
            MiListaEnlazada posiciones = new MiListaEnlazada();

            Nodo? actual = _inicio;
            int posicion = 0;

            while (actual != null)
            {
                if (actual.Dato == valor)
                    posiciones.Agregar(posicion);

                actual = actual.Siguiente;
                posicion++;
            }

            cronometro.Stop();
            nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
            return posiciones;
        }

        // Métodos de ordenamiento

        // Burbuja: compara pares de nodos vecinos e intercambia sus datos.
        public void OrdenamientoBurbuja(out long nanosegundos)
        {
            Stopwatch cronometro = Stopwatch.StartNew();

            if (_cantidad > 1)
            {
                Nodo? limite = null;
                bool huboIntercambio;

                do
                {
                    huboIntercambio = false;
                    Nodo actual = _inicio!;

                    while (actual.Siguiente != limite)
                    {
                        Nodo siguiente = actual.Siguiente!;

                        if (actual.Dato > siguiente.Dato)
                        {
                            int temporal = actual.Dato;
                            actual.Dato = siguiente.Dato;
                            siguiente.Dato = temporal;
                            huboIntercambio = true;
                        }
                        actual = siguiente;
                    }
                    limite = actual;
                } while (huboIntercambio);
            }

            cronometro.Stop();
            nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
        }

        // Selección: en cada recorrido busca el nodo con el valor mínimo de la parte sin ordenar y lo intercambia con la primera posición.
        public void OrdenamientoSeleccion(out long nanosegundos)
        {
            Stopwatch cronometro = Stopwatch.StartNew();

            Nodo? posicionActual = _inicio;

            while (posicionActual != null)
            {
                Nodo minimo = posicionActual;
                Nodo? recorrido = posicionActual.Siguiente;

                while (recorrido != null)
                {
                    if (recorrido.Dato < minimo.Dato)
                        minimo = recorrido;
                    recorrido = recorrido.Siguiente;
                }

                if (minimo != posicionActual)
                {
                    int temporal = posicionActual.Dato;
                    posicionActual.Dato = minimo.Dato;
                    minimo.Dato = temporal;
                }
                posicionActual = posicionActual.Siguiente;
            }

            cronometro.Stop();
            nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
        }

        // Inserción: desprende cada nodo de la lista original y lo enlaza en su posición correcta dentro de una lista ya ordenada.
        public void OrdenamientoInsercion(out long nanosegundos)
        {
            Stopwatch cronometro = Stopwatch.StartNew();

            Nodo? pendiente = _inicio;
            Nodo? ordenada = null;
            Nodo? ultimo = null;

            while (pendiente != null)
            {
                Nodo nodo = pendiente;
                pendiente = pendiente.Siguiente;
                nodo.Siguiente = null;

                if (ordenada == null)
                {
                    ordenada = nodo;
                    ultimo = nodo;
                }
                else if (nodo.Dato < ordenada.Dato)
                {
                    nodo.Siguiente = ordenada;
                    ordenada = nodo;
                }
                else if (nodo.Dato >= ultimo!.Dato)
                {
                    ultimo.Siguiente = nodo;
                    ultimo = nodo;
                }
                else
                {
                    Nodo anterior = ordenada;
                    while (anterior.Siguiente!.Dato <= nodo.Dato)
                        anterior = anterior.Siguiente!;

                    nodo.Siguiente = anterior.Siguiente;
                    anterior.Siguiente = nodo;
                }
            }

            _inicio = ordenada;
            _fin = ultimo;

            cronometro.Stop();
            nanosegundos = MedidorTiempo.ANanosegundos(cronometro.ElapsedTicks);
        }

        // Auxiliares para las pruebas

        // Devuelve una copia independiente de la lista
        public MiListaEnlazada Copiar()
        {
            MiListaEnlazada copia = new MiListaEnlazada();
            Nodo? actual = _inicio;

            while (actual != null)
            {
                copia.Agregar(actual.Dato);
                actual = actual.Siguiente;
            }
            return copia;
        }

        // Verifica que la lista esté en orden ascendente
        public bool EstaOrdenada()
        {
            Nodo? actual = _inicio;

            while (actual != null && actual.Siguiente != null)
            {
                if (actual.Dato > actual.Siguiente.Dato)
                    return false;
                actual = actual.Siguiente;
            }
            return true;
        }
    }
}