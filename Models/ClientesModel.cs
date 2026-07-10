using System.ComponentModel.DataAnnotations;

namespace EvFi_Sistema_de_Gestión_de_Peluquería.Models
{
    public class ClientesModel
    {
        [Key]
        public int ClienteId { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre del cliente")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
        [RegularExpression(@"^[0-9+\-\s]{7,15}$", ErrorMessage = "Ingrese un teléfono válido.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "Ingrese un correo electrónico válido.")]
        [StringLength(100, ErrorMessage = "El correo no puede superar los 100 caracteres.")]
        [Display(Name = "Correo electrónico")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "El género es obligatorio.")]
        [StringLength(20, ErrorMessage = "El género no puede superar los 20 caracteres.")]
        [RegularExpression("Masculino|Femenino|Otro", ErrorMessage = "El género debe ser Masculino, Femenino u Otro.")]
        [Display(Name = "Género")]
        public string Genero { get; set; } = string.Empty;

        public ICollection<CitasModel> Citas { get; set; } = new List<CitasModel>();
    }
}