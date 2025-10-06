using System.ComponentModel.DataAnnotations;

namespace WpfUsuariosEF.Models
{
    public class Usuario
    {
        public int Id { get; set; }
        [Required, MaxLength(50)]
        public string Nombre { get; set; } = string.Empty;
        [Required, MaxLength(100)]
        public string Correo { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;
    }
}
