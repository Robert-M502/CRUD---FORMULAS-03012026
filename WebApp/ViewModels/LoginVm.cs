using System.ComponentModel.DataAnnotations;

namespace WebApp.ViewModels
{
    public class LoginVm
    {
        [Required(ErrorMessage = "El campo Usuario es obligatorio.")]
        [Display(Name = "Usuario")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "El campo Contraseña es obligatorio.")]
        [DataType(DataType.Password)]
        [Display(Name = "Contraseña")]
        public string Password { get; set; } = null!;

        public string? ReturnUrl { get; set; }
    }
}
