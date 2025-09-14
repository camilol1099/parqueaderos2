using Entidad;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logica
{
    public interface IcrudLiquidacion
    {
        string Agregar(Liquidacion liquidacion);
       
        List<Liquidacion> ObtenerTodas();
        
        bool Eliminar(int Placa);
    }
}
