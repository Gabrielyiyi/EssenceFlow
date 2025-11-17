using EssenceFloww.Data;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EssenceFloww.Models
{
    public class PerfilOlfativo
    {
        [Key]
        public int PerfilId { get; set; }

        [ForeignKey("Usuario")]
        public string UserId { get; set; } // FK a AspNetUsers (GUID string)
        public virtual ApplicationUser Usuario { get; set; }

        public string FamiliaPreferida { get; set; } // Matching positivo
        public string FamiliaNoDeseada { get; set; } // Filtro negativo
        public string IntensidadDeseada { get; set; } // Sutil, Moderada
    }

}
