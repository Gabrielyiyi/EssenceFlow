// (Asegúrate de que el namespace coincida, ej: EssenceFloww.Models)
namespace EssenceFloww.Models
{
    // Usamos esto para mostrar la info combinada en la tabla
    public class PedidoViewModel
    {
        public int PedidoId { get; set; }
        public DateTime FechaPedido { get; set; }
        public string Estado { get; set; }
        public decimal PrecioVenta { get; set; }

        // Datos combinados
        public string NombreCliente { get; set; }
        public string NombrePerfume { get; set; }
    }
}