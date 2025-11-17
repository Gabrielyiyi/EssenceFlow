// Archivo: Models/UserViewModel.cs
namespace EssenceFloww.Models
{
    public class UserViewModel
    {
        public string UserId { get; set; }
        public string NombreCompleto { get; set; }
        public string Email { get; set; }
        public string PlanSuscripcion { get; set; }
        public string DireccionEnvio { get; set; }

        // El campo 'Roles' se comenta o elimina porque fallaba
        // public string Roles { get; set; } 

        // CAMPO NUEVO:
        public string PerfilResumen { get; set; }
    }
}