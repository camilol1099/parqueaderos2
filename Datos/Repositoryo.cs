using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Datos
{
    public class Repositoryo
    {
        public string GuardarLiquidacion(Liquidacion liquidacion)
        {
            try
            {
                using (StreamWriter escribir = new StreamWriter(ruta, true))
                {
                    escribir.WriteLine($"{liquidacion.NombreEmpleado};{liquidacion.IdentificacionEmpleado};" +
                    $"{liquidacion.NumeroLiquidacion.ToString()};{liquidacion.SalarioDevengado.ToString()};{liquidacion.DiasIncapacidad.ToString()};" +
                    $"{liquidacion.ObligadoAPagar};{liquidacion.SalarioDiario.ToString()};{liquidacion.ValorDejadoDePercibir.ToString()};" +
                    $"{liquidacion.PorcentajeAplicado.ToString()};{liquidacion.ValorCalculadoIncapacidad.ToString()};" +
                    $"{liquidacion.ValorAPagar.ToString()}");
                }
                return "Liquidación registrada exitosamente.";
            }
            catch (Exception ex)
            {
                return "Error al almacenar la liquidación: " + ex.Message;
            }
        }
    }
}
