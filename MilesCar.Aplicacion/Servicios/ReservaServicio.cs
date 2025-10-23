using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MilesCar.Dominio;
using MilesCar.Dominio.Repositorio;
using MilesCar.Dominio.Interfaces;
using MilesCar.Dominio.Dtos;
using MilesCar.Aplicacion.Interfaces;
using System.Collections;

namespace MilesCar.Aplicacion.Servicios
{
    public class ReservaServicio : IServicioCRUD<Reservas>
    {
        private readonly IRepositorio<Reservas> repoReserva;

        public ReservaServicio(IRepositorio<Reservas> _repoReserva)
        {
            repoReserva = _repoReserva;
        }

        public Reservas Agregar(Reservas entidad)
        {
            if (entidad == null)
                throw new ArgumentNullException("La reserva no puede ir vacío");
            if (ObtenerId(entidad) != null)
                throw new ArgumentNullException("La reserva ya existe en el sistema");

            return repoReserva.Agregar(entidad);
        }

        public void Editar(Reservas entidad)
        {
            if (ObtenerId(entidad) == null)
                throw new ArgumentNullException("La reserva no existe en el sistema.");

            repoReserva.Editar(entidad);
        }

        public void Eliminar(Reservas entidad)
        {
            if (ObtenerId(entidad) == null)
                throw new ArgumentNullException("La reserva no existe en el sistema.");

            repoReserva.Eliminar(entidad);
        }

        public List<Reservas> Listar()
        {
            return repoReserva.Listar();
        }

        public Reservas ObtenerId(Reservas Entidad)
        {
            return repoReserva.ObtenerId(Entidad);
        }
    }
}
