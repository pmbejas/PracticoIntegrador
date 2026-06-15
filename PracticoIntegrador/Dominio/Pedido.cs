using System;
using System.Collections.Generic;
using System.Text;

namespace PracticoIntegrador.Dominio
{
    public class Pedido
    {
        public int Id { get; set; }
        public int ClienteId { get; set; }
        public DateTime Fecha { get; set; }
    }
}
