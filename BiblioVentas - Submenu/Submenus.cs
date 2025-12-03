using BiblioVentas_Clases;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BiblioVentas_Submenu
{
    public class Submenus
    {
        public static void SubmenuVentas()
        {
            int sub;
            do
            {
                sub = Ventas.Venta();

                switch (sub)
                {
                    case 0:
                        VBoleta.MostrarBoleta();
                        break;
                    case 1:
                        Console.Clear();
                        Console.WriteLine("Seguimos trabajando...");
                        Console.ResetColor();
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 2:
                        Console.Clear();
                        Console.WriteLine("Seguimos trabajando...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 3:
                        Console.Clear();
                        Console.WriteLine("Seguimos trabajando...");
                        Console.ReadKey();
                        Console.Clear();
                        break;
                    case 4:
                        Console.Clear();
                        break;
                }
            }
            while (sub != 4);
        }
    }
}
