using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MilesCar.Dominio.Dtos;
using MilesCar.Dominio.Enumeraciones;

namespace MilesCar.Dominio.Dtos
{
    public class Reservas
    {
        public Guid GuidReserva { get; set; }   
        public Usuario Usuario { get; set; }
        public Vehiculo Vehiculo { get; set; } 
        public Localidad LocalidadRecogida { get; set; }
        public Localidad LocalidadDevolucion { get; set; }
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }
        public DateTime Estado { get; set; }

        public EstadoReserva estadoReserva { get; set; }
    }
}
