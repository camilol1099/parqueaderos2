using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entidad
{
    public class Liquidacion
    {
        public int Tipovehiculo { get; set; }
        public string Placa { get; set; }
        public int Horasparqueo { get; set; }
        public string Marca { get; set; }
        public decimal ValorDejadoPagar { get; set; }
        public decimal ValorCalculado { get; set; }
        public decimal ValorFinal { get; set; }
        public decimal ValorMinimo { get; set; } = 4000;
    
        public Liquidacion(int tipovehiculo, string placa,int horas, string marca, decimal valordejadopagar, decimal valorcalculado, decimal valorfinal, decimal valorminimo)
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
