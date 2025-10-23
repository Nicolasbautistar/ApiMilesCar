using MilesCar.Dominio.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Aplicacion.Interfaces
{
    public interface IServicioCRUD<TEntidad> 
        :IAgregar<TEntidad>, IEditar<TEntidad>, IEliminar<TEntidad>, IListar<TEntidad>
    {
    }
}
