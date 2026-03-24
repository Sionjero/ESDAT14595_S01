using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace listaenlazada
{
    internal class Locomotora
    {

        public Vagon Primero { get; set; }
        public void Imprime()
        {
            Vagon temp = Primero;
            while(temp != null)
            {
                Console.WriteLine($"{temp.Dato}, ");
                temp = temp.Sig;
            }
        }
    }
}
