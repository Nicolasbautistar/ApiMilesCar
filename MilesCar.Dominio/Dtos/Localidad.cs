using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MilesCar.Dominio.Dtos;

namespace MilesCar.Dominio.Dtos
{
    public class Localidad
    {
        public string Nombre { get; set; }

        public Mercado Mercado { get; set; }
    }
}
