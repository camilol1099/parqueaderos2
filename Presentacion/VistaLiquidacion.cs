using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Logica;
using Entidad;

namespace Presentacion
{
    public class VistaLiquidacion
    {  ServicioLiquid servicioLiquidacion =new ServicioLiquid();

        public void MenuLiquidacion()
        {
            int opcion;
            

            do
            {
                Console.Clear();
                Console.SetCursorPosition(20, 4); Console.WriteLine("G E S T I O N  L I Q U I DA C I O N");
                Console.SetCursorPosition(20, 6); Console.WriteLine("1. Agregar Parqueo");
                Console.SetCursorPosition(20, 8); Console.WriteLine("2. Consultar  parqueo");
                Console.SetCursorPosition(20, 10); Console.WriteLine("3. Eliminar  parqueo ");
                Console.SetCursorPosition(20, 12); Console.WriteLine("0. Salir");

                Console.SetCursorPosition(20, 20); Console.WriteLine("Seleccione una opción: ");
                Console.SetCursorPosition(44, 20); opcion = int.Parse(Console.ReadLine());

                switch (opcion)
                {
                    case 1:
                        CapturarDatos();
                        break;
                    case 2:
                        ConsultarTodos();
                        break;
                    case 3:
                        Eliminar();
                        break;
               
                }

            } while (opcion != 0);
        }

        private void ConsultarTodos()
        {
            int salto = 0;
            Console.Clear();
            Console.SetCursorPosition(12, 2); Console.WriteLine("L I S T A D O  D E  P A R Q U E O S");
            Console.SetCursorPosition(12, 3); Console.WriteLine("==========================================================================");
            Console.SetCursorPosition(12, 4); Console.WriteLine("PLACA     HORAS   TIPO         VALOR DEJADO   VALOR CALCULADO   VALOR FINAL");
            Console.SetCursorPosition(12, 5); Console.WriteLine("==========================================================================");

            foreach (var item in servicioLiquidacion.ObtenerTodas())
            {
                Console.SetCursorPosition(12, 6 + salto); Console.Write(item.Placa);
                Console.SetCursorPosition(22, 6 + salto); Console.Write(item.Horasparqueo);
                Console.SetCursorPosition(30, 6 + salto); Console.Write(item.Tipovehiculo);
                Console.SetCursorPosition(44, 6 + salto); Console.Write($"{item.ValorDejadoPagar,10:N0}");
                Console.SetCursorPosition(60, 6 + salto); Console.Write($"{item.ValorCalculado,10:N0}");
                Console.SetCursorPosition(78, 6 + salto); Console.Write($"{item.ValorFinal,10:N0}");
                salto++;
            }

            Console.SetCursorPosition(12, 7 + salto);
            Console.WriteLine("==========================================================================");
            Console.ReadKey();
        }


        private void CapturarDatos()
        {
            
            Liquidacion liquidacion = new Liquidacion();
            Console.Clear();
            Console.WriteLine("=== INFORMACIÓN DEL VEHÍCULO ===");
            Console.Write("Placa: ");
            liquidacion.Placa = Console.ReadLine();
            Console.Write("Marca: ");
            liquidacion.Marca = Console.ReadLine();
            Console.Write("Horas de parqueo: ");
            liquidacion.Horasparqueo = int.Parse(Console.ReadLine());
            Console.WriteLine("Seleccione tipo de vehículo (1. Moto, 2. Carro, 3. Camión): ");
            liquidacion.Tipovehiculo = int.Parse(Console.ReadLine());
            string men = servicioLiquidacion.Agregar(liquidacion);
            Console.WriteLine(men);
            Console.ReadKey();
        }

        private void Eliminar()
        {

        }

    }
}
