using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Configuration;
using System.Text;
using System.Threading.Tasks;

namespace Mibiblioteca
{
    public class Class1
    {
       static  string[] Vproductos = {"zapatos 43", "inca cola 600ml", "oreo 120g", "inca chips 90g" };
        static float[] Vprecios = {144f,2.2f,1f,5f };

        public void mostrar() { 
        
            for (int i = 0; i < Vproductos.Length; i++) { 
              Console.WriteLine("{0} S/. {1}", Vproductos[i], Vprecios[i]);
            
            }        
        }
        public void ordenar()
        {

            for (int i = 0; i < Vproductos.Length; i++)
            {

                for (int j = 0; j < Vproductos.Length - 1; j++)
                {
                    string producto1 = Vproductos[j]; 
                    string producto2 = Vproductos[j + 1];
                    //"inca cola 600ml", "oreo 120g", "inca chips 90g"

                    if (producto1[0] > producto2[0])
                    {
                        string aux = Vproductos[j];
                        Vproductos[j] = Vproductos[j + 1];
                        Vproductos[j + 1] = aux;

                    }

                }

            }
            mostrar();
        }
        public void buscar() {
            Console.WriteLine("ingrese el nombre del producto a buscar: ");
            string buscando = Console.ReadLine();
            bool encontrado = false;
            Console.WriteLine("╔═════════════════════╦═══════════╗");
            Console.WriteLine("║      PRODUCTOS      ║  PRECIOS  ║ ");
            Console.WriteLine("╠═════════════════════╬═══════════╣");

            for (int i = 0;i < Vproductos.Length;i++) {
                if (Vproductos[i].Contains(buscando))
                { 
                    Console.WriteLine("║{0,-21}║ S/. {1,-6}║", Vproductos[i], Vprecios[i]);
                    encontrado = true;
                }
               
            }
            if (!encontrado) {
                Console.WriteLine("║      Producto no encontrado     ║");
            }

            Console.WriteLine("╚═════════════════════╩═══════════╝");
        }
    }
}
