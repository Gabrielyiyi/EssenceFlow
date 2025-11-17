using System.ComponentModel.DataAnnotations;

// Asegúrate de que el namespace sea el de tu proyecto (ej: EssenceFloww.Models)
namespace EssenceFloww.Models
{
    public class Perfume
    {
        [Key]
        public int PerfumeId { get; set; }

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MaxLength(100)]
        public string NombreFragancia { get; set; }

        [MaxLength(50)]
        public string Marca { get; set; } // La marca puede ser opcional

        [Required(ErrorMessage = "La familia olfativa es obligatoria.")]
        [MaxLength(30)]
        public string FamiliaOlfativa { get; set; }

        [Required(ErrorMessage = "La nota principal es obligatoria.")]
        [MaxLength(30)]
        public string NotaPrincipal { get; set; }

        // Validación Lógica: No puedes tener stock negativo.
        [Range(1, int.MaxValue, ErrorMessage = "El stock de muestras debe ser 1 o más.")]
        public int StockMuestrasMl { get; set; }

        // Validación Lógica: No puedes tener stock negativo.
        [Range(1, int.MaxValue, ErrorMessage = "El stock de botellas debe ser 1 o más.")]
        public int StockBotellas { get; set; }
    }
}