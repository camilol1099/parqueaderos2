using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public class LogicaLiquidacion
    {
        public string RegistroLiquidacion(string placa,string tipo, string marca, int Horas )
        {
            Liquidacion liquida =new Liquidacion();
            Random rnd = new Random();
            liquida.Horasparqueo = Horas;
            liquida.Placa = placa;
            liquida.Marca = marca;


          
            liquidacion.ValorDejadoPagar = liquidacion.Horas * liquidacion.TarifaHora;

           
            if (horas <= 2)
            {
                liquidacion.PorcentajeAplicado = 100;
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar;
            }
            else if (horas <= 10)
            {
                liquidacion.PorcentajeAplicado = 90;
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar * 0.9;
            }
            else if (horas <= 24)
            {
                liquidacion.PorcentajeAplicado = 80;
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar * 0.8;
            }
            else
            {
                // Cobro fijo por día
                int dias = (int)Math.Ceiling(horas / 24.0);
                liquidacion.PorcentajeAplicado = 0; // Tarifa fija
                liquidacion.ValorCalculado = dias * 70000;
            }

            // Aplicar valor mínimo
            liquidacion.ValorFinal = (liquidacion.ValorCalculado < liquidacion.ValorMinimo)
                                    ? liquidacion.ValorMinimo
                                    : liquidacion.ValorCalculado;

            return liquidacion;
            
        }
    }
}
