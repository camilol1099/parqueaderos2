using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Presentacion
{
    public class Menu
    {    

            public void MenuPrincipal()
            {
                int opcion;

                do
                {
                    Console.Clear();
                    Console.SetCursorPosition(17, 4); Console.Write("M E N U   P R I N C I P A L");
                    Console.SetCursorPosition(20, 12); Console.Write("Seleccione una opción: ");
                    Console.SetCursorPosition(20, 6); Console.Write("1. Gestion Parqueo  ...");
                    Console.SetCursorPosition(20, 8); Console.Write("0. Salir");
                    Console.SetCursorPosition(44, 12); opcion = int.Parse(Console.ReadLine());

                    switch (opcion)
                    {
                        case 1:
                            VistaLiquidacion vistaLiquidacion = new VistaLiquidacion();
                            vistaLiquidacion.MenuLiquidacion();
                            break;
                        default:
                            break;
                    }

                } while (opcion != 0);
            }



        
    }
}
