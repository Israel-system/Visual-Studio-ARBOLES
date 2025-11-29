using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace conAppArbolesP3A
{
    internal class Arbol
    {
        //PROPIEDADES
        public Nodo Raiz { get; set; }
        //CONSTRUCTORES
        public Arbol()
        {
            Raiz = null;
        }

        //FUNCIONALIDAD


        public void insertarNodo(double dato)
        {
            Raiz = insertaNodoRecursivo(Raiz, dato);
        }


        public Nodo insertaNodoRecursivo(Nodo nodo, double dato)
        {
            Nodo nuevo = new Nodo(dato);


            if (nodo == null)
            {
                return nuevo;
            }

            if (dato < nodo.Dato)
            {
                nodo.Izq = insertaNodoRecursivo(nodo.Izq, dato);
            }
            else
            {
                nodo.Der = insertaNodoRecursivo(nodo.Der, dato);
            }

            return nodo;
        }
        public void inorden(Nodo nodo)
        {
            if (nodo != null)
            {
                inorden(nodo.Izq);
                Console.Write(nodo.Dato + "\t");
                inorden(nodo.Der);
            }
        }


        public void preorden(Nodo nodo)
        {
            if (nodo != null)
            {
                Console.Write(nodo.Dato + "\t"); 
                preorden(nodo.Izq);
                preorden(nodo.Der);
            }
        }
        public void postorden(Nodo nodo)
        {
            if (nodo != null)
            {
                postorden(nodo.Izq); 
                postorden(nodo.Der);
                Console.Write(nodo.Dato + "\t");
            }
        }
    }
}

