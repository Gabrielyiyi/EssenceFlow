using EssenceFloww.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EssenceFloww.Models
{
    public class HistorialEnvio
    {
        [Key]
        public int EnvioId { get; set; }

        [ForeignKey("Usuario")]
        public string UserId { get; set; }
        public virtual ApplicationUser Usuario { get; set; }

        [ForeignKey("Perfume")]
        public int PerfumeId { get; set; }
        public virtual Perfume Perfume { get; set; }

        public DateTime FechaEnvio { get; set; } = DateTime.UtcNow;

        // Feedback del usuario (1-5)
        public int? CalificacionCliente { get; set; }
    }
}
