using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace conAppArbolesP3A
{
    internal class Nodo
    {
        //PROPIEDADES
        public Nodo Izq  { get; set; }
        public double Dato { get; set; }
        public Nodo Der { get; set; }
        //CONSTRUCTORES
        public Nodo(double dato)
        {
            Izq = null;
            Der = null;
            Dato = dato;                
        }
    }
}
