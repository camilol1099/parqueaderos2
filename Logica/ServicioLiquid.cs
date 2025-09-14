using Entidad;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Cache;
using System.Text;
using System.Threading.Tasks;
using Datos;

namespace Logica
{
    public class ServicioLiquid : IcrudLiquidacion
    {
        Repositoryo repo = new Repositoryo();
        public string Agregar(Liquidacion liquidacion)
        {
            if (liquidacion == null)
            {
                return "❌ No existe parqueo.";
            }

            decimal tarifaHora;

            switch (liquidacion.Tipovehiculo)
            {
                case 1: // Moto
                    tarifaHora = 2000;
                    break;
                case 2: // Carro
                    tarifaHora = 4000;
                    break;
                case 3: // Camión
                    tarifaHora = 6000;
                    break;
                default:
                    return "⚠ Tipo de vehículo no válido. Use: 1=Moto, 2=Carro, 3=Camión.";
            }

            // 1. Valor base
            liquidacion.ValorDejadoPagar = liquidacion.Horasparqueo * tarifaHora;

            // 2. Descuentos por tiempo
            if (liquidacion.Horasparqueo <= 2)
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar;
            else if (liquidacion.Horasparqueo <= 10)
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar * 0.90m;
            else if (liquidacion.Horasparqueo <= 24)
                liquidacion.ValorCalculado = liquidacion.ValorDejadoPagar * 0.80m;
            else
            {
                int dias = (int)Math.Ceiling(liquidacion.Horasparqueo / 24.0);
                liquidacion.ValorCalculado = dias * 70000;
            }

            // 3. Valor mínimo
            liquidacion.ValorFinal = liquidacion.ValorCalculado < liquidacion.ValorMinimo
                ? liquidacion.ValorMinimo
                : liquidacion.ValorCalculado;

            // 4. Guardar en lista/archivo (ejemplo: lista en memoria)
           
           
            repo.GuardarEnArchivo(liquidacion);

            return $" Parqueo registrado. Placa: {liquidacion.Placa}, " +
                   $"Tipo: {liquidacion.Tipovehiculo}, " +
                   $"Valor a pagar: ${liquidacion.ValorFinal:N0}";
        }





        public bool Eliminar(int Placa)
        {
            return false;
        }

        public List<Liquidacion> ObtenerTodas()
        {
            return repo.ObtenerTodas();
        }
    }
}
