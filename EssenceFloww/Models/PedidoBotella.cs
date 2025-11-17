using System.ComponentModel.DataAnnotations;

namespace EssenceFloww.Models
{
    public class PedidoBotella
    {
        [Key]
        public int PedidoId { get; set; }
        public string UserId { get; set; }
        public int PerfumeId { get; set; }
        public DateTime FechaPedido { get; set; } = DateTime.UtcNow;
        public string Estado { get; set; } = "Procesando"; // Procesando, Enviado, Entregado
        public decimal PrecioVenta { get; set; }
    }

}
