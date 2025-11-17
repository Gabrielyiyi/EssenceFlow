using EssenceFloww.Models;
using Microsoft.AspNetCore.Identity;

namespace EssenceFloww.Data
{
    // Add profile data for application users by adding properties to the ApplicationUser class
    public class ApplicationUser : IdentityUser
    {
        [PersonalData]
        public string NombreCompleto { get; set; }

        [PersonalData]
        public string DireccionEnvio { get; set; }

        // "Basico", "Premium", "Inactiva"
        public string PlanSuscripcion { get; set; } = "Inactiva";

        public DateTime? FechaProximoPago { get; set; }

        // Relación: Un cliente tiene un perfil olfativo
        public virtual PerfilOlfativo? PerfilOlfativo { get; set; }

        // Relación: Un cliente tiene muchos envíos
        public virtual ICollection<HistorialEnvio> HistorialEnvios { get; set; }
    }

}
