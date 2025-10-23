using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MilesCar.Dominio.Enumeraciones
{
    public enum EstadoReserva
    {
        Activa = 1, //Reserva que tiene el atributo disponible del vehiculo en 0
        Pendiente = 2, //No se ha completado la reserva por fecha.
        Cerrada = 3, //Ya se cumplió la reserva
        Cancelada = 4 //Reserva eliminada
    }
}
