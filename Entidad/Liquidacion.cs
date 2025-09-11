using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Liquidacion
    {
        public string Tipovehiculo { get; set; }
        public string Placa { get; set; }
        public int Horasparqueo { get; set; }
        public string Marca { get; set; }
        public double ValorDejadoPagar { get; set; }
        public double ValorCalculado { get; set; }
        public double ValorFinal { get; set; }
        public double ValorMinimo { get; set; }
    
        public Liquidacion(string tipovehiculo, string placa,int horas, string marca, double valordejadopagar, double valorcalculado, double valorfinal, double valorminimo)
        {
            Tipovehiculo= tipovehiculo;
            Placa = placa;
            Horasparqueo= horas;
            Marca = marca;
            ValorDejadoPagar = valordejadopagar;
            ValorCalculado = valorcalculado;
            ValorFinal= valorfinal;
            ValorMinimo= valorminimo;

        }

        public Liquidacion()
        {
        }
    }
}
