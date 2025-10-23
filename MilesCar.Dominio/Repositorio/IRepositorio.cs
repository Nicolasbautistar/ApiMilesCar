using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MilesCar.Dominio.Interfaces;

namespace MilesCar.Dominio.Repositorio
{
    public interface IRepositorio <TEntidad> 
        :IAgregar<TEntidad>, IEditar<TEntidad>, IEliminar<TEntidad>, IListar<TEntidad>
    {
    }
}
