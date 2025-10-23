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
    public class MercadoServicio : IServicioRead<Mercado>
    {
        private readonly IRepositorio<Mercado> repoMercado;

        public MercadoServicio(IRepositorio<Mercado> _repoMercado)
        {
            repoMercado = _repoMercado;
        }

        public List<Mercado> Listar()
        {
            return repoMercado.Listar();
        }

        public Mercado ObtenerId(Mercado Entidad)
        {
            return repoMercado.ObtenerId(Entidad);
        }
    }
}
