using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MilesCar.Dominio.Dtos;

namespace MilesCar.Dominio.Dtos
{
    public class Vehiculo
    {
        public string Placa { get; set; }
        public int anio { get; set; }
        public string Marca { get; set; }
        public string Color { get; set; }
        public Localidad Localidad { get; set; }
        public bool Disponible { get; set; }        
    }
}
