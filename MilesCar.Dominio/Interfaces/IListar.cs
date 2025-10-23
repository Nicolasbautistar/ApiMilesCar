using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Dominio.Interfaces
{
    public interface IListar<TEntidad>
    {
        List<TEntidad> Listar();

        TEntidad ObtenerId(TEntidad Entidad);
    }
}
