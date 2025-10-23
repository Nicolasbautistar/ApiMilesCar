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
    public class UsuarioServicio : IServicioCRUD<Usuario>
    {
        private readonly IRepositorio<Usuario> repoUsuario;
        public UsuarioServicio(IRepositorio<Usuario> _repoUsuario)
        {
            repoUsuario = _repoUsuario;
        }

        public Usuario Agregar(Usuario entidad)
        {
            if (entidad == null)
                throw new ArgumentNullException("El usuario no puede ir vacío");
            if (ObtenerId(entidad) != null)
                throw new ArgumentNullException("El usuario ya existe en el sistema");

            return repoUsuario.Agregar(entidad);
        }

        public void Editar(Usuario entidad)
        {
            if (ObtenerId(entidad) == null)
                throw new ArgumentNullException("El usuario no existe en el sistema.");

            repoUsuario.Editar(entidad);
        }

        public void Eliminar(Usuario entidad)
        {
            if (ObtenerId(entidad) == null)
                throw new ArgumentNullException("El usuario no existe en el sistema.");

            repoUsuario.Eliminar(entidad);
        }

        public List<Usuario> Listar()
        {
            return repoUsuario.Listar();
        }

        public Usuario ObtenerId(Usuario Entidad)
        {
            return repoUsuario.ObtenerId(Entidad);
        }
    }
}
 