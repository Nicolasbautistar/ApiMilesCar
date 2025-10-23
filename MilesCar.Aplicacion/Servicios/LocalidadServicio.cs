using MilesCar.Aplicacion.Interfaces;
using MilesCar.Dominio.Dtos;
using MilesCar.Dominio.Repositorio;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Aplicacion.Servicios
{
    public class LocalidadServicio : IServicioRead<Localidad>
    {
        private readonly IRepositorio<Localidad> repoLocalidad;

        public LocalidadServicio(IRepositorio<Localidad> _repoLocalidad)
        {
            repoLocalidad = _repoLocalidad;
        }

        public List<Localidad> Listar()
        {
            return repoLocalidad.Listar();
        }

        public Localidad ObtenerId(Localidad Entidad)
        {
            return repoLocalidad.ObtenerId(Entidad);
        }
    }
}
