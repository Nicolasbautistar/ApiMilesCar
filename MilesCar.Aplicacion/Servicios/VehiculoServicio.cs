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
    public class VehiculoServicio : IServicioRead<Vehiculo>
    {
        private readonly IRepositorio<Vehiculo> repoVehiculo;

        public VehiculoServicio(IRepositorio<Vehiculo> _repoVehiculo)
        {
            repoVehiculo = _repoVehiculo;
        }

        public List<Vehiculo> Listar()
        {
            return repoVehiculo.Listar();
        }

        public Vehiculo ObtenerId(Vehiculo Entidad)
        {
            return repoVehiculo.ObtenerId(Entidad);
        }
    }
}
