using System.ComponentModel.DataAnnotations;

namespace Lab3UlisesSoto.DTOs
{
    public class UserCreateDto
    {
        [Required(ErrorMessage = "El nombre es obligatorio")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El apellido es obligatorio")]
        public string Apellido { get; set; } = string.Empty;

        [Required(ErrorMessage = "El email es obligatorio")]
        [EmailAddress(ErrorMessage = "Email no válido")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "La contraseña es obligatoria")]
        [MinLength(6, ErrorMessage = "La contraseña debe tener al menos 6 caracteres")]
        public string Password { get; set; } = string.Empty;

        public string? CodigoEstudiante { get; set; }

        [Required(ErrorMessage = "El rol es obligatorio")]
        public int RoleId { get; set; }

        [Required(ErrorMessage = "La empresa es obligatoria")]
        public string Empresa { get; set; } = string.Empty;

        [Required(ErrorMessage = "La universidad es obligatoria")]
        public string Universidad { get; set; } = string.Empty;
    }

    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string? CodigoEstudiante { get; set; }
        public string RolNombre { get; set; } = string.Empty;
        public string Empresa { get; set; } = string.Empty;
        public string Universidad { get; set; } = string.Empty;
        public bool Activo { get; set; }
    }
}