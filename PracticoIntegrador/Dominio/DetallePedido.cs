using System;
using System.Collections.Generic;
using System.Text;

namespace PracticoIntegrador.Dominio
{
    public class DetallePedido
    {
        public int PedidoId { get; set; }
        public int ProductoId { get; set; }
        public int Cantidad { get; set; }
        public decimal PrecioUnitario { get; set; }
    }
}
