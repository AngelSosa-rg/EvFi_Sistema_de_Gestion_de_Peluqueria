using System.ComponentModel.DataAnnotations;

namespace EvFi_Sistema_de_Gestión_de_Peluquería.Models
{
    public class EstilistasModel
    {
        [Key]
        public int EstilistaId { get; set; }

        [Required(ErrorMessage = "El nombre del estilista es obligatorio.")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "El nombre debe tener entre 3 y 100 caracteres.")]
        [Display(Name = "Nombre del estilista")]
        public string Nombre { get; set; } = string.Empty;

        [Required(ErrorMessage = "La especialidad es obligatoria.")]
        [StringLength(80, ErrorMessage = "La especialidad no puede superar los 80 caracteres.")]
        [Display(Name = "Especialidad")]
        public string Especialidad { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [StringLength(15, ErrorMessage = "El teléfono no puede superar los 15 caracteres.")]
        [RegularExpression(@"^[0-9+\-\s]{7,15}$", ErrorMessage = "Ingrese un teléfono válido.")]
        [Display(Name = "Teléfono")]
        public string Telefono { get; set; } = string.Empty;

        [Required(ErrorMessage = "El horario es obligatorio.")]
        [StringLength(100, ErrorMessage = "El horario no puede superar los 100 caracteres.")]
        [Display(Name = "Horario de atención")]
        public string Horario { get; set; } = string.Empty;

        public ICollection<CitasModel> Citas { get; set; } = new List<CitasModel>();
    }
}