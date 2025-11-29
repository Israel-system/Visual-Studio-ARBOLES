namespace conAppArbolesP3A
{
    internal class Program
    {
        static void Main(string[] args)
        {
            
            Arbol arbol = new Arbol();
            bool swMenu = true;
            while (swMenu)
            {
                Console.WriteLine(" * * * GESTIONANDO ARBOLES * * *");
                Console.WriteLine("1. AGREGAR NODO");
                Console.WriteLine("2. RECORRER EN INORDEN");
                Console.WriteLine("3. RECORRER EN PREORDEN");
                Console.WriteLine("4. RECORRER EN POSTORDEN");
                Console.WriteLine("5. SALIR");
                int opc = int.Parse(Console.ReadLine());


                switch (opc)
                {
                    case 1:
                        {
                            //Nodo nuevo = new Nodo (8);
                            Console.WriteLine("Ingrese dato: ");
                            double valor = double.Parse(Console.ReadLine()); 
                            arbol.insertarNodo(valor);
                        }
                        break;
                    case 2: 
                        {
                            Console.WriteLine(" * * * RECORRIDO EN INDORDEN * * *");
                            arbol.inorden(arbol.Raiz);
                        } 
                        break;
                    case 3: 
                        {
                            Console.WriteLine(" * * * RECORRIDO EN PREORDEN * * *");
                            arbol.preorden(arbol.Raiz);
                        }
                        break;
                    case 4: 
                        {
                            Console.WriteLine(" * * * RECORRIDO EN POSTORDEN * * *");
                            arbol.postorden(arbol.Raiz);
                        } 
                        break;
                    case 5: { swMenu = false; }
                        break;
                    default:
                        {
                            Console.WriteLine("Opcion no valida !!!!!");
                        }
                        break;
                }
                
            }
        }
    }
}
