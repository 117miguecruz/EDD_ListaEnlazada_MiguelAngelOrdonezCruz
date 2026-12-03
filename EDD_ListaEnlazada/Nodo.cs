using System;
using System.Collections.Generic;
using System.Text;

namespace EDD_ListaEnlazada
{
    public class Nodo
    {
        public int Dato;
        public Nodo? Siguiente;

        public Nodo(int dato)
        {
            Dato = dato;
            Siguiente = null;
        }
    }
}