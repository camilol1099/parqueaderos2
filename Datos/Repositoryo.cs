using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Entidad;

namespace Datos
{
    public class Repositoryo
    {
        string ruta = "liquidaciones.txt";
        public void GuardarEnArchivo(Liquidacion liquidacion)
        {
           

            try
            {
                using (StreamWriter writer = new StreamWriter(ruta, true)) // true = append
                {
                    writer.WriteLine($"{liquidacion.Placa};{liquidacion.Marca};{liquidacion.Tipovehiculo};" +
                                     $"{liquidacion.Horasparqueo};{liquidacion.ValorDejadoPagar};" +
                                     $"{liquidacion.ValorCalculado};{liquidacion.ValorFinal}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al guardar en archivo: {ex.Message}");
            }
        }

        public List<Liquidacion> ObtenerTodas()
        {
            List<Liquidacion> lista = new List<Liquidacion>();

            try
            {
                if (File.Exists(ruta))
                {
                    using (StreamReader reader = new StreamReader(ruta))
                    {
                        string linea;
                        while ((linea = reader.ReadLine()) != null)
                        {
                            var datos = linea.Split(';');
                            Liquidacion liq = new Liquidacion
                            {
                                Placa = datos[0],
                                Marca = datos[1],
                                Tipovehiculo = int.Parse(datos[2]),
                                Horasparqueo = int.Parse(datos[3]),
                                ValorDejadoPagar = decimal.Parse(datos[4]),
                                ValorCalculado = decimal.Parse(datos[5]),
                                ValorFinal = decimal.Parse(datos[6])
                            };
                            lista.Add(liq);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Error al leer archivo: {ex.Message}");
            }

            return lista;
        }

    }
}
